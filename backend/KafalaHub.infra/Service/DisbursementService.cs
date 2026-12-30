using FluentValidation;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service.Disbursements;
using KafalaHub.Core.Storage;
using KafalaHub.Core.Constants;
using KafalaHub.Core.Service;
namespace KafalaHub.infra.Service
{
    public class DisbursementService(
        IDisbursementRepository disbursementRepository,
        IUserRepository userRepository,
        IBeneficiaryRepository beneficiaryRepository,
        INeedCategoryRepository needCategoryRepository,
        ISponsorshipRepository sponsorshipRepository,
        IFileStorageService fileStorageService,
        IValidator<CreateDisbursementDto> createValidator,
        IValidator<UpdateDisbursementDto> updateValidator,
        IValidator<ApproveDisbursementDto> approveValidator,
        IValidator<RejectDisbursementDto> rejectValidator, IAuditService auditService) : IDisbursementService
    {
        public async Task<DisbursementResponseDto> RequestDisbursementAsync(CreateDisbursementDto dto, int requestedById)
        {

            await createValidator.ValidateAndThrowAsync(dto);
            if (requestedById <= 0)
                throw new ArgumentException("RequestedById must be greater than zero.");

            if (!await userRepository.ExistsAsync(requestedById))
                throw new NotFoundException($"User {requestedById} was not found.");
            if (!await beneficiaryRepository.ExistsAsync(dto.BeneficiaryId))
                throw new NotFoundException($"Beneficiary {dto.BeneficiaryId} was not found.");

            if (!await needCategoryRepository.ExistsAsync(dto.NeedCategoryId))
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

        public async Task<PagedResultDto<DisbursementResponseDto>> GetPagedAsync(DisbursementQueryDto query)
        {
            if (query.Status.HasValue && !Enum.IsDefined(query.Status.Value))
                throw new ArgumentException("Invalid disbursement status value.");

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await disbursementRepository.GetPagedAsync(
                query.Status,
                pageNumber,
                pageSize
                );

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
        public async Task<DisbursementResponseDto> ApproveDisbursementAsync(int disbursementId, ApproveDisbursementDto dto, int adminId)
        {
            await approveValidator.ValidateAndThrowAsync(dto);

            if (adminId <= 0)
                throw new ArgumentException("AdminId must be greater than zero.");

            if (!await userRepository.ExistsAsync(adminId))
                throw new NotFoundException($"Admin user {adminId} was not found.");

            var disbursement = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            if (disbursement.Status != DisbursementStatus.Requested)
                throw new ArgumentException($"Cannot approve a disbursement in '{disbursement.Status}' status. Only Requested disbursements can be approved.");

            var summary = await disbursementRepository.GetFinancialSummaryDataAsync(
                disbursement.BeneficiaryId,
                disbursement.NeedCategoryId);

            var availableBalance = dto.FundingSource == DisbursementFundingSource.Sponsorship
                ? summary.AvailableSponsorshipBalance
                : summary.AvailableCategoryBalance;

            if (availableBalance < disbursement.Amount)
                throw new ArgumentException(
                    $"Insufficient balance in '{dto.FundingSource}'. Available: {availableBalance:F2}, Requested: {disbursement.Amount:F2}.");

            disbursement.Status = DisbursementStatus.Approved;
            disbursement.FundingSource = dto.FundingSource;
            disbursement.DecidedById = adminId;
            disbursement.DecisionAt = DateTime.UtcNow;

            await disbursementRepository.UpdateAsync(disbursement);

            await auditService.LogAsync(AuditActions.DisbursementApproved, AuditEntities.Disbursement, disbursement.Id,
                $"Amount {disbursement.Amount:F2}, funded from {dto.FundingSource}.");

            // TODO (FR-23 / FR-24): Notify disbursement.RequestedById that the request was approved

            var updated = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId) ?? disbursement;
            return updated.ToDto();
        }

        public async Task<DisbursementResponseDto> RejectDisbursementAsync(int disbursementId, RejectDisbursementDto dto, int adminId)
        {
            await rejectValidator.ValidateAndThrowAsync(dto);

            if (adminId <= 0)
                throw new ArgumentException("AdminId must be greater than zero.");

            if (!await userRepository.ExistsAsync(adminId))
                throw new NotFoundException($"Admin user {adminId} was not found.");

            var disbursement = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            if (disbursement.Status != DisbursementStatus.Requested)
                throw new ArgumentException($"Cannot reject a disbursement in '{disbursement.Status}' status. Only Requested disbursements can be rejected.");

            disbursement.Status = DisbursementStatus.Rejected;
            disbursement.DecisionReason = dto.Reason.Trim();
            disbursement.DecidedById = adminId;
            disbursement.DecisionAt = DateTime.UtcNow;

            await disbursementRepository.UpdateAsync(disbursement);

            await auditService.LogAsync(AuditActions.DisbursementRejected, AuditEntities.Disbursement, disbursement.Id,
                $"Reason: {disbursement.DecisionReason}");

            var updated = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId) ?? disbursement;
            return updated.ToDto();
        }

        public async Task<DisbursementResponseDto> MarkAsPaidAsync(int disbursementId)
        {
            var disbursement = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            if (disbursement.Status != DisbursementStatus.Approved)
                throw new ArgumentException($"Cannot mark a disbursement as Paid from '{disbursement.Status}' status. It must be Approved first.");

            disbursement.Status = DisbursementStatus.Paid;
            disbursement.PaidAt = DateTime.UtcNow;

            await disbursementRepository.UpdateAsync(disbursement);
            await auditService.LogAsync(AuditActions.DisbursementPaid, AuditEntities.Disbursement, disbursement.Id,
                $"Amount {disbursement.Amount:F2}.");
            return disbursement.ToDto();
        }
        public async Task<BeneficiaryFinancialSummaryDto> GetFinancialSummaryAsync(int beneficiaryId, int needCategoryId)
        {
            if (beneficiaryId <= 0)
                throw new ArgumentException("BeneficiaryId must be greater than zero.");

            if (needCategoryId <= 0)
                throw new ArgumentException("NeedCategoryId must be greater than zero.");

            if (!await beneficiaryRepository.ExistsAsync(beneficiaryId))
                throw new NotFoundException($"Beneficiary {beneficiaryId} was not found.");

            if (!await needCategoryRepository.ExistsAsync(needCategoryId))
                throw new NotFoundException($"Need category {needCategoryId} was not found.");

            return await disbursementRepository.GetFinancialSummaryDataAsync(beneficiaryId, needCategoryId);
        }

        public async Task<ChildDisbursementsForSponsorDto> GetPaidForSponsorAsync(int beneficiaryId, int sponsorId)
        {
            if (beneficiaryId <= 0)
                throw new ArgumentException("BeneficiaryId must be greater than zero.");

            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");

            if (!await beneficiaryRepository.ExistsAsync(beneficiaryId))
                throw new NotFoundException($"Beneficiary {beneficiaryId} was not found.");

            var isSponsor = await sponsorshipRepository.IsSponsorOfBeneficiaryAsync(sponsorId, beneficiaryId);
            if (!isSponsor)
                throw new ForbiddenException("You can only view disbursements for children you actively sponsor.");

            var allPaid = await disbursementRepository.GetPaidByBeneficiaryAsync(beneficiaryId);
            return allPaid.ToSponsorDisbursementsDto(); ;
        }



        public async Task<DisbursementResponseDto> UpdateDisbursementAsync(int disbursementId, UpdateDisbursementDto dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);

            var disbursement = await disbursementRepository.GetByIdAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            if (disbursement.Status != DisbursementStatus.Requested)
                throw new ArgumentException(
                    $"Cannot update a disbursement in '{disbursement.Status}' status. Only Requested disbursements can be updated.");

            if (!await beneficiaryRepository.ExistsAsync(dto.BeneficiaryId))
                throw new NotFoundException($"Beneficiary {dto.BeneficiaryId} was not found.");

            if (!await needCategoryRepository.ExistsAsync(dto.NeedCategoryId))
                throw new NotFoundException($"Need category {dto.NeedCategoryId} was not found.");

            if (dto.Invoice is not null)
            {
                disbursement.InvoiceUrl = await fileStorageService.SaveInvoiceAsync(dto.Invoice);
            }

            disbursement.BeneficiaryId = dto.BeneficiaryId;
            disbursement.NeedCategoryId = dto.NeedCategoryId;
            disbursement.Amount = dto.Amount;
            disbursement.Description = dto.Description.Trim();

            await disbursementRepository.UpdateAsync(disbursement);

            var updated = await disbursementRepository.GetByIdWithDetailsAsync(disbursementId) ?? disbursement;
            return updated.ToDto();
        }

        public async Task DeleteDisbursementAsync(int disbursementId)
        {
            var disbursement = await disbursementRepository.GetByIdAsync(disbursementId)
                ?? throw new NotFoundException($"Disbursement {disbursementId} was not found.");

            if (disbursement.Status != DisbursementStatus.Requested)
                throw new ArgumentException(
                    $"Cannot delete a disbursement in '{disbursement.Status}' status. Only Requested disbursements can be deleted.");

            await disbursementRepository.DeleteAsync(disbursement);
        }

    }



}

