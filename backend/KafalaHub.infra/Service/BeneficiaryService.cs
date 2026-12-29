using FluentValidation;
using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using KafalaHub.Core.Storage;
using KafalaHub.Core.Validators;
using KafalaHub.Core.Constants;

namespace KafalaHub.infra.Service
{
    public class BeneficiaryService(IBeneficiaryRepository beneficiaryRepository,
        INeedCategoryRepository needCategoryRepository,
        IValidator<CreateBeneficiaryRequest> validator,
        IValidator<GetWaitingBeneficiariesRequest> waitingBeneficiariesValidator,
        IValidator<UpdateBeneficiaryRequest> updateValidator,
        IFileStorageService fileStorageService, IAuditService auditService
        ) : IBeneficiaryService
    {
        public async Task<CreateBeneficiaryResponse> GetBeneficiaryByIdAsync(int id)
        {
            var beneficiary = await beneficiaryRepository.GetByIdAsync(id);

            if (beneficiary == null)
            {
                throw new NotFoundException($"Beneficiary with ID {id} not found.");
            }
            return beneficiary.ToDto();
        }
        public async Task<CreateBeneficiaryResponse> CreateBeneficiaryAsync(int currentUserId, CreateBeneficiaryRequest request,
            FileUploadDto? photo,
            CancellationToken ct = default)
        {
            // Validate the data request
            await validator.ValidateAndThrowAsync(request);

            // Retrieve the selected need categories when creating a beneficiary
            var categoryIds = request.NeedCategoryIds;
            var categories = await needCategoryRepository.GetByIdsAsync(categoryIds);

            if (categories.Count != categoryIds.Count)
            {
                throw new NotFoundException("One or more selected need categories were not found.");
            }
            var beneficiary = request.ToEntity(currentUserId, categories);
            beneficiary.GuardianPhone =
                  PhoneRules.Normalize(request.GuardianPhone);
            if (photo != null)
            {
                // Save the photo to storage and get the URL
                var photoUrl = await fileStorageService.SaveBeneficiaryPhotoAsync(photo, ct);
                beneficiary.PhotoUrl = photoUrl;
            }
            await beneficiaryRepository.AddAsync(beneficiary);// Save the new beneficiary and relationships to the database
            return beneficiary.ToDto();

        }

        //update beneficiary info
        public async Task UpdateBeneficiaryAsync(int id, UpdateBeneficiaryRequest request, FileUploadDto? photo, CancellationToken ct = default)
        {
            await updateValidator.ValidateAndThrowAsync(request, ct);
            // 1. Get existng beneficiary
            var beneficiary = await beneficiaryRepository.GetByIdAsync(id);

            if (beneficiary == null)
            {
                throw new NotFoundException(
                    $"Beneficiary with ID {id} not found.");
            }

            // 2. Update basic information
            beneficiary.UpdateFrom(request);

            // 3. Update need categories only if provided
            if (request.NeedCategoryIds is not null)
            {
                var categoryIds = request.NeedCategoryIds
                    .Distinct()
                    .ToList();

                var categories = await needCategoryRepository.GetByIdsAsync(
                    categoryIds
                );

                if (categories.Count != categoryIds.Count)
                {
                    throw new NotFoundException(
                        "One or more selected need categories were not found.");
                }

                beneficiary.BeneficiaryNeeds.Clear();

                foreach (var category in categories)
                {
                    beneficiary.BeneficiaryNeeds.Add(new BeneficiaryNeed
                    {
                        BeneficiaryId = beneficiary.Id,
                        NeedCategoryId = category.Id
                    });
                }
            }

            // 4. Update photo only if provided
            if (photo is not null)
            {
                beneficiary.PhotoUrl =
                    await fileStorageService.SaveBeneficiaryPhotoAsync(
                        photo, ct
                    );
            }

            // 5. Save changes
            await beneficiaryRepository.SaveChangesAsync(ct);
            await auditService.LogAsync(AuditActions.BeneficiaryEdited, AuditEntities.Beneficiary, beneficiary.Id,
                $"Updated the details of {beneficiary.FullName}.");
        }
        // 11 fr
        public async Task<PublicBeneficiaryDetailsResponse> GetPublicDetailsByIdAsync(int id)
        {
            var beneficiary = await beneficiaryRepository.GetDetailsByIdAsync(id);

            if (beneficiary == null)
            {
                throw new NotFoundException($"Beneficiary with ID {id} not found.");
            }

            if (beneficiary.Status != BeneficiaryStatus.Waiting)

            {
                throw new ForbiddenException("You are not allowed to view this beneficiary.");
            }
            return beneficiary.ToPublicDetailsDto();
        }
        public async Task<BeneficiaryStaffDetailsResponse> GetStaffDetailsByIdAsync(int id)
        {
            var beneficiary = await beneficiaryRepository.GetDetailsByIdAsync(id);
            if (beneficiary == null)
            {
                throw new NotFoundException($"Beneficiary with ID {id} not found.");
            }
            return beneficiary.ToStaffDetailsDto();
        }

        public async Task<BeneficiaryHistoryResponse> GetHistoryByIdAsync(int id)
        {
            // Get beneficiary with its sponsorship and donation history
            var beneficiary = await beneficiaryRepository.GetHistoryByIdAsync(id);

            if (beneficiary == null)
            {
                throw new NotFoundException($"Beneficiary with ID {id} not found.");
            }
            // Map beneficiary entity to history response DTO
            return beneficiary.ToHistoryDto();
        }


        public async Task<PagedResultDto<PublicBeneficiaryResponse>> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default)
        {
            // validate search request
            await waitingBeneficiariesValidator.ValidateAndThrowAsync(request, ct);
            // Get beneficiaries from repository
            var (beneficiaries, totalCount) =
                await beneficiaryRepository.GetWaitingBeneficiariesAsync(
                    request, ct);
            // Map to public DTOs
            var items = beneficiaries
                .Select(b => b.ToPublicDto()).ToList();
            // calculate total pages
            var totalPages = totalCount == 0
               ? 0
              : (int)Math.Ceiling(
              totalCount / (double)request.PageSize);

            return new PagedResultDto<PublicBeneficiaryResponse>(
                Items: items,
                PageNumber: request.PageNumber,
                PageSize: request.PageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: request.PageNumber > 1,
                HasNextPage: request.PageNumber < totalPages
            );
        }
        //10 add all status as list
        public async Task<List<BeneficiaryListResponse>> GetAllBeneficiariesAsync(BeneficiaryStatus? status, CancellationToken ct = default)
        {
            var beneficiaries = await beneficiaryRepository.GetAllAsync(status, ct);

            return beneficiaries.Select(b => b.ToListDto()).ToList();

        }

        //get beneficiaries for the Disbursemnt lookup (Waiting and Sponsored only)
        public async Task<List<BeneficiaryLookupResponse>> GetBeneficiariesForLookupAsync(CancellationToken ct = default)
        {
            var beneficiaries = await beneficiaryRepository.GetBeneficiariesForLookupAsync(ct);
            return beneficiaries
                .Select(b => new BeneficiaryLookupResponse( //Projection
                    b.Id,
                    b.FullName
                    ))
                .ToList();
        }

        public async Task UpdateBeneficiaryStatusAsync(int id, UpdateBeneficiaryStatusRequest request,
             CancellationToken ct = default)
        {
            // 1. validate the requested status
            if (!Enum.IsDefined(typeof(BeneficiaryStatus), request.Status) ||
                request.Status == BeneficiaryStatus.Sponsored)
            {
                throw new ValidationException(
                    "Status must be either Waiting or Inactive.");
            }

            // 2. get the beneficiary
            var beneficiary = await beneficiaryRepository.GetByIdAsync(id);

            if (beneficiary == null)
            {
                throw new NotFoundException(
                    $"Beneficiary with ID {id} not found.");
            }

            // 3. Sponsored beneficiaries cannot be changed
            if (beneficiary.Status == BeneficiaryStatus.Sponsored)
            {
                throw new ConflictException(
                    "Sponsored beneficiaries cannot change their status.");
            }

            // 4. If the status is already the requested status, do nothing
            if (beneficiary.Status == request.Status)
            {
                return;
            }

            // 5. Update the status
            beneficiary.Status = request.Status;

            // 6. Save changes
            await beneficiaryRepository.SaveChangesAsync(ct);
            await auditService.LogAsync(AuditActions.BeneficiaryEdited, AuditEntities.Beneficiary, beneficiary.Id,
                $"Changed the status of {beneficiary.FullName} to {request.Status}.");
        }

    }
}
