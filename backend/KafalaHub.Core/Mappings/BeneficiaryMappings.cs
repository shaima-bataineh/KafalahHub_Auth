using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Mappings
{
    public static class BeneficiaryMappings
    {
        public static CreateBeneficiaryResponse ToDto(this Beneficiary beneficiary)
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
        public static Beneficiary ToEntity(this CreateBeneficiaryRequest request, int currentUserId, List<NeedCategory> categories)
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
        public static PublicBeneficiaryResponse ToPublicDto(this Beneficiary beneficiary)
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
                beneficiary.PhotoUrl
            );
        }
    }
}