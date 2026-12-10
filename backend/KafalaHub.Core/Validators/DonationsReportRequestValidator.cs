using FluentValidation;
using KafalaHub.Core.DTOs.Reports;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators
{
    public class DonationsReportRequestValidator : AbstractValidator<DonationsReportRequest>
    {
        public DonationsReportRequestValidator()
        {
            RuleFor(x => x.From).NotEqual(default(DateOnly)).WithMessage("From date is required.");
            RuleFor(x => x.To).NotEqual(default(DateOnly)).WithMessage("To date is required.");
            RuleFor(x => x)
                .Must(x => x.From <= x.To)
                .When(x => x.From != default && x.To != default)
                .WithMessage("From date cannot be later than To date.");
        }
    }
}
