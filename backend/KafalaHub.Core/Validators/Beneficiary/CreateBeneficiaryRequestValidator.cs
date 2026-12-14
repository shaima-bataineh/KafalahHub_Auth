using FluentValidation;
using KafalaHub.Core.DTOs.Beneficiary;

namespace KafalaHub.Core.Validators.Beneficiary
{
    public class CreateBeneficiaryRequestValidator : AbstractValidator<CreateBeneficiaryRequest>
    {
        public CreateBeneficiaryRequestValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(60);

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .LessThan(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.Gender).IsInEnum();

            RuleFor(x => x.City).NotEmpty().MaximumLength(50);
            RuleFor(x => x.GuardianName).NotEmpty().MaximumLength(100);

            RuleFor(x => x.GuardianPhone)
                .NotEmpty()
                .MustBeValidPhone()
                .WithMessage("Guardian phone must be a valid phone number.");

            RuleFor(x => x.MonthlyNeed)
          .GreaterThan(0);

            RuleFor(x => x.NeedCategoryIds)
             .NotEmpty()
              .Must(ids => ids.All(id => id > 0))
             .WithMessage("All need category IDs must be greater than zero.")
             .Must(ids => ids.Distinct().Count() == ids.Count)
             .WithMessage("Duplicate need category IDs are not allowed.");

            RuleFor(x => x.Story)
                .NotEmpty()
                .MaximumLength(2000)
                .WithMessage("Story must not exceed 2000 characters.");
            RuleFor(x => x.SchoolGrade)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("School grade must not exceed 100 characters.");
        }
    }
}
