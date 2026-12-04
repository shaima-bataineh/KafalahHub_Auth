using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class StaffDonationQueryDtoValidator : AbstractValidator<StaffDonationQueryDto>
    {

        public StaffDonationQueryDtoValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Invalid donation status value.");

            RuleFor(x => x.SponsorId)
                .GreaterThan(0)
                .When(x => x.SponsorId.HasValue)
                .WithMessage("SponsorId must be greater than zero.");

            RuleFor(x => x.NeedCategoryId)
                .GreaterThan(0)
                .When(x => x.NeedCategoryId.HasValue)
                .WithMessage("NeedCategoryId must be greater than zero.");

            RuleFor(x => x.FromDate)
                .Must((query, fromDate) => fromDate!.Value.Date <= query.ToDate!.Value.Date)
                .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
                .WithMessage("FromDate cannot be later than ToDate.");
        }
    }
}
