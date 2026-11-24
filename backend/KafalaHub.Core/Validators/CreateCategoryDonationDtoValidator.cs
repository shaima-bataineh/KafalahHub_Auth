using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class CreateCategoryDonationDtoValidator : AbstractValidator<CreateCategoryDonationDto>
    {
        public CreateCategoryDonationDtoValidator()
        {
            RuleFor(x => x.NeedCategoryId)
                .GreaterThan(0)
                .WithMessage("NeedCategoryId must be greater than zero.");

            RuleFor(x => x.Amount)
                .GreaterThanOrEqualTo(10m)
                .WithMessage("Donation amount must be at least 10 USD.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true)
                .WithMessage("Amount cannot have more than 2 decimal places.");
        }
    }
}
