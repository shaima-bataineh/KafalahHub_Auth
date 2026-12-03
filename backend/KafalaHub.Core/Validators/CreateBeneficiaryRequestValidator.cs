using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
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
        }
    }
}
