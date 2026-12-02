using FluentValidation;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Validators.Disbursements
{
    public class UpdateDisbursementDtoValidator : AbstractValidator<UpdateDisbursementDto>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".pdf"];
        private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp", "application/pdf"];
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public UpdateDisbursementDtoValidator()
        {
            RuleFor(x => x.BeneficiaryId)
                .GreaterThan(0).WithMessage("BeneficiaryId must be greater than zero.");

            RuleFor(x => x.NeedCategoryId)
                .GreaterThan(0).WithMessage("NeedCategoryId must be greater than zero.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

            When(x => x.Invoice is not null, () =>
            {
                RuleFor(x => x.Invoice!.Length)
                    .GreaterThan(0).WithMessage("Invoice file cannot be empty.")
                    .LessThanOrEqualTo(MaxFileSizeBytes).WithMessage("Invoice file size cannot exceed 5 MB.");

                RuleFor(x => x.Invoice!.FileName)
                    .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                    .WithMessage("Allowed invoice extensions are: .jpg, .jpeg, .png, .webp, .pdf.");

                RuleFor(x => x.Invoice!.ContentType)
                    .Must(ct => AllowedContentTypes.Contains(ct.ToLowerInvariant()))
                    .WithMessage("Invalid invoice MIME type.");
            });
        }
    }
}