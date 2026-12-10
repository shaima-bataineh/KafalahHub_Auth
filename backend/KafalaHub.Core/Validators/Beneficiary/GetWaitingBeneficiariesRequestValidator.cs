using FluentValidation;
using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Validators.Beneficiary
{
    public class GetWaitingBeneficiariesRequestValidator : AbstractValidator<GetWaitingBeneficiariesRequest>

    {
        public GetWaitingBeneficiariesRequestValidator()
        {
            // pagination validation
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            //city validate
            RuleFor(x => x.City)
                .MaximumLength(50)
                .Must(city => city!.Trim().Any(char.IsLetter))

                .When(x => !string.IsNullOrEmpty(x.City))
                .WithMessage("City must contain at least one letter.");


            // age validation
            RuleFor(x => x.MinAge)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinAge.HasValue)
                .WithMessage("Minimum age must be greater than or equal to zero.");

            RuleFor(x => x.MaxAge)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxAge.HasValue);

            RuleFor(x => x)
                .Must(x =>
                !x.MinAge.HasValue ||
                !x.MaxAge.HasValue ||
                x.MinAge.Value <= x.MaxAge.Value)
                .WithMessage("MinAge cannot be greater than MaxAge");

            // gender

            RuleFor(x => x.Gender)
                .Must(g =>
                !g.HasValue ||
                Enum.IsDefined(typeof(Gender), g.Value))
                .WithMessage("Invalid gender value.");

            // need category
            RuleFor(x => x.NeedCategoryId)
                .Must(id => !id.HasValue || id.Value > 0)
                .WithMessage("NeedCategoryId must be grater than zero.");

            // sorting validate
            RuleFor(x => x.SortBy)
                .IsInEnum()
                .WithMessage("Invalid sorting option.");

        }
    }
}
