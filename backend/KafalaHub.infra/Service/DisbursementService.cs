using FluentValidation;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service.Disbursements;
using KafalaHub.Core.Storage;

namespace KafalaHub.infra.Service
{
    public class DisbursementService(
     IDisbursementRepository disbursementRepository,
     IFileStorageService fileStorageService, IValidator<CreateDisbursementDto> createValidator) : IDisbursementService
    {
        public async Task<DisbursementResponseDto> RequestDisbursementAsync(CreateDisbursementDto dto, int requestedById, CancellationToken ct = default)
        {

            await createValidator.ValidateAndThrowAsync(dto, ct);
            if (requestedById <= 0)
                throw new ArgumentException("RequestedById must be greater than zero.");

            if (!await disbursementRepository.UserExistsAsync(requestedById))
                throw new NotFoundException($"User {requestedById} was not found.");
            if (!await disbursementRepository.BeneficiaryExistsAsync(dto.BeneficiaryId))
                throw new NotFoundException($"Beneficiary {dto.BeneficiaryId} was not found.");

            if (!await disbursementRepository.NeedCategoryExistsAsync(dto.NeedCategoryId))
                throw new NotFoundException($"Need category {dto.NeedCategoryId} was not found.");

            var invoiceUrl = await fileStorageService.SaveInvoiceAsync(dto.Invoice);
            var entity = dto.ToEntity(requestedById, invoiceUrl);

            var saved = await disbursementRepository.AddAsync(entity);
            var fullEntity = await disbursementRepository.GetByIdWithDetailsAsync(saved.Id) ?? saved;

            return fullEntity.ToDto();
        }

       
        public async Task<DisbursementResponseDto> GetByIdAsync(int disbursementId)
        {
            var disbursement = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            return disbursement.ToDto();
        }

        public async Task<List<DisbursementResponseDto>> GetAllAsync()
        {
            var list = await disbursementRepository.GetAllWithDetailsAsync();
            return list.Select(d => d.ToDto()).ToList();
        }

   
        private const int MaxPageSize = 50;

        public async Task<PagedResultDto<DisbursementResponseDto>> GetPagedAsync(
            DisbursementQueryDto query,
            CancellationToken ct = default)
        {
            if (query.Status.HasValue && !Enum.IsDefined(query.Status.Value))
                throw new ArgumentException("Invalid disbursement status value.");

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await disbursementRepository.GetPagedAsync(
                query.Status,
                pageNumber,
                pageSize,
                ct);

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            var mappedItems = items.Select(d => d.ToDto()).ToList();

            return new PagedResultDto<DisbursementResponseDto>(
                Items: mappedItems,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: pageNumber > 1,
                HasNextPage: pageNumber < totalPages
            );
        }

    }



}

