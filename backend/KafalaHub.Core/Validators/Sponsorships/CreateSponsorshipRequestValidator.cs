using FluentValidation;
using KafalaHub.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators.Sponsorships
{
    public class CreateSponsorshipRequestValidator:AbstractValidator<CreateSponsorshipRequestDto>
    {
        public CreateSponsorshipRequestValidator()
        {
            RuleFor(x => x.BeneficiaryId)
                .GreaterThan(0)
                .WithMessage("Beneficiary ID must be greater than zero.");

            RuleFor(x => x.MonthlyAmount)
                .GreaterThan(0)
                .WithMessage("Monthly amount must be greater than zero.");
        }
    }
}
