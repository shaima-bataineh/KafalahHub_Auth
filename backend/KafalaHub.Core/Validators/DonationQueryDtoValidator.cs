using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class DonationQueryDtoValidator : AbstractValidator<DonationQueryDto>
    {
        public DonationQueryDtoValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Invalid donation status value.");
        }
    }
}
