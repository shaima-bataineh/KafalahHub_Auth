using FluentValidation;
using KafalaHub.Core.DTOs.Beneficiary;

namespace KafalaHub.Core.Validators
{
    public class UpdateBeneficiaryRequestValidator
        : AbstractValidator<UpdateBeneficiaryRequest>
    {
        public UpdateBeneficiaryRequestValidator()
        {
            RuleFor(x => x.GuardianPhone)
                .Must(phone =>
                    string.IsNullOrWhiteSpace(phone) ||
                    PhoneRules.IsValid(phone))
                .WithMessage("Phone number is not valid.");
        }
    }
}