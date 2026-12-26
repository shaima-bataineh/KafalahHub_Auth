
using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Validators;
using System.Net.NetworkInformation;

namespace KafalaHub.Core.Mappings
{
    public static class BeneficiaryMappings
    {
        // FR-08 Convert Beneficiary Entity to Create Response DTO
        public static CreateBeneficiaryResponse ToDto(
            this Beneficiary beneficiary)
        {
            return new CreateBeneficiaryResponse(
                beneficiary.Id,
                beneficiary.FullName,
                beneficiary.FirstName,
                beneficiary.DateOfBirth,
                beneficiary.Gender,
                beneficiary.City,
                beneficiary.GuardianName,
                beneficiary.GuardianPhone,
                beneficiary.SchoolGrade,
                beneficiary.Story,
                beneficiary.MonthlyNeed,
                beneficiary.BeneficiaryNeeds
                    .Select(bn => bn.NeedCategoryId)
                    .ToList(),
                beneficiary.Status,
                beneficiary.PhotoUrl
            );
        }

        // FR-08: Convert Create Request DTO to Beneficiary Entity
        public static Beneficiary ToEntity(
            this CreateBeneficiaryRequest request,
            int currentUserId,
            List<NeedCategory> categories)
        {
            return new Beneficiary
            {
                FullName = request.FullName,
                FirstName = request.FirstName,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                City = request.City,
                GuardianName = request.GuardianName,
                GuardianPhone = request.GuardianPhone,
                SchoolGrade = request.SchoolGrade,
                Story = request.Story,
                MonthlyNeed = request.MonthlyNeed,

                CreatedById = currentUserId,
                Status = BeneficiaryStatus.Waiting,

                BeneficiaryNeeds = categories.Select(category =>
                    new BeneficiaryNeed
                    {
                        NeedCategoryId = category.Id
                    }).ToList()
            };
        }

        // FR9 Convert Beneficiary Entity to Public Response DTO
        public static PublicBeneficiaryResponse ToPublicDto(
            this Beneficiary beneficiary)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var age = today.Year - beneficiary.DateOfBirth.Year;

            if (beneficiary.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            return new PublicBeneficiaryResponse(
                beneficiary.Id,
                beneficiary.FirstName,
                age,
                beneficiary.City,
                beneficiary.Story,
                beneficiary.PhotoUrl,
                beneficiary.Status
            );
        }


        public static PublicBeneficiaryDetailsResponse ToPublicDetailsDto(
            this Beneficiary beneficiary)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var age = today.Year - beneficiary.DateOfBirth.Year;

            if (beneficiary.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            return new PublicBeneficiaryDetailsResponse(
                beneficiary.Id,
                beneficiary.FirstName,
                age,
                beneficiary.City,
                beneficiary.Story,
                beneficiary.PhotoUrl,
                beneficiary.MonthlyNeed,
                beneficiary.BeneficiaryNeeds
                    .Select(bn => new NeedCategoryResponse(
                        bn.NeedCategory.Id,
                        bn.NeedCategory.Name,
                        bn.NeedCategory.Description
                    ))
                    .ToList()
            );
        }

        // 10
        public static BeneficiaryListResponse ToListDto(
            this Beneficiary beneficiary)
        {
            return new BeneficiaryListResponse(
                beneficiary.Id,
                beneficiary.FullName,
                beneficiary.FirstName,
                beneficiary.DateOfBirth,
                beneficiary.Gender,
                beneficiary.City,
                beneficiary.GuardianName,
                beneficiary.GuardianPhone,
                beneficiary.SchoolGrade,
                beneficiary.Story,
                beneficiary.MonthlyNeed,
                beneficiary.BeneficiaryNeeds.Select(bn => new BeneficiaryNeedCategoryDto(
                    bn.NeedCategoryId,
                    bn.NeedCategory.Name
                    )).ToList(),
                beneficiary.Status,
                beneficiary.PhotoUrl
                );
        }
        // FR-11: Convert Beneficiary Entity to Details Response DTO
        public static BeneficiaryStaffDetailsResponse ToStaffDetailsDto(
            this Beneficiary beneficiary)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var age = today.Year - beneficiary.DateOfBirth.Year;

            if (beneficiary.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            return new BeneficiaryStaffDetailsResponse(
                beneficiary.Id,
                beneficiary.FullName,
                age,
                beneficiary.City,
                beneficiary.Story,
                beneficiary.PhotoUrl,
                beneficiary.MonthlyNeed,
                Needs: beneficiary.BeneficiaryNeeds
                .Select(bn => new NeedCategoryResponse(
                        bn.NeedCategory.Id,
                        bn.NeedCategory.Name,
                        bn.NeedCategory.Description
                    ))
                    .ToList(),
                Status: beneficiary.Status.ToString()

            );
        }

        // FR-11: Convert Beneficiary Entity to Sponsorship and Payment History DTO
        public static BeneficiaryHistoryResponse ToHistoryDto(
            this Beneficiary beneficiary)
        {
            return new BeneficiaryHistoryResponse(
                beneficiary.Id,

                beneficiary.Sponsorships
                    .Select(s => new SponsorshipHistoryResponse(
                        s.Id,
                        s.SponsorId,
                        s.MonthlyAmount,
                        s.Status,
                        s.RequestedAt,
                        s.DecisionAt,
                        s.DecisionReason,
                        s.StartDate,
                        s.NextDueDate,
                        s.EndDate,

                        s.Donations
                            .Select(d => new DonationHistoryResponse(
                                d.Id,
                                d.Amount,
                                d.Status,
                                d.GatewayReference,
                                d.PaidAt,
                                d.CreatedAt
                            ))
                            .ToList()
                    ))
                    .ToList()
            );
        }


        // Update existing Beneficiary from Update Request
        public static void UpdateFrom(
    this Beneficiary beneficiary,
    UpdateBeneficiaryRequest request)
        {
            if (request.FullName is not null)
                beneficiary.FullName = request.FullName;

            if (request.FirstName is not null)
                beneficiary.FirstName = request.FirstName;

            if (request.DateOfBirth.HasValue)
                beneficiary.DateOfBirth = request.DateOfBirth.Value;

            if (request.Gender.HasValue)
                beneficiary.Gender = request.Gender.Value;

            if (request.City is not null)
                beneficiary.City = request.City;

            if (request.GuardianName is not null)
                beneficiary.GuardianName = request.GuardianName;

            if (!string.IsNullOrWhiteSpace(request.GuardianPhone))
            {
                beneficiary.GuardianPhone =
                    PhoneRules.Normalize(request.GuardianPhone);
            }

            if (request.SchoolGrade is not null)
                beneficiary.SchoolGrade = request.SchoolGrade;

            if (request.Story is not null)
                beneficiary.Story = request.Story;

            if (request.MonthlyNeed.HasValue)
                beneficiary.MonthlyNeed = request.MonthlyNeed.Value;
        }

    }
}