using FluentValidation;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Validators.Disbursements
{
    public class DisbursementValidators
    {
        public class CreateDisbursementDtoValidator : AbstractValidator<CreateDisbursementDto>
        {
            private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".pdf"];
            private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp", "application/pdf"];
            private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

            public CreateDisbursementDtoValidator()
            {
                RuleFor(x => x.BeneficiaryId)
                    .GreaterThan(0).WithMessage("BeneficiaryId must be greater than zero.");

                RuleFor(x => x.NeedCategoryId)
                    .GreaterThan(0).WithMessage("NeedCategoryId must be greater than zero.");

                RuleFor(x => x.Amount).NotNull().WithMessage("Amount is required.")
                    .GreaterThan(0).WithMessage("Disbursement amount must be greater than zero.");

                RuleFor(x => x.Description)
                    .NotEmpty().WithMessage("Description is required.")
                    .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

                RuleFor(x => x.Invoice)
                    .NotNull().WithMessage("Invoice file is required.");

                When(x => x.Invoice is not null, () =>
                {
                    RuleFor(x => x.Invoice.Length)
                        .GreaterThan(0).WithMessage("Invoice file cannot be empty.")
                        .LessThanOrEqualTo(MaxFileSizeBytes).WithMessage("Invoice file size must not exceed 5 MB.");

                    RuleFor(x => x.Invoice)
                        .Must(HasValidFileType)
                        .WithMessage("Invoice must be an image (.jpg, .jpeg, .png, .webp) or a PDF (.pdf).");
                });
            }

            private static bool HasValidFileType(FileUploadDto file)
            {
                var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                return !string.IsNullOrWhiteSpace(ext)
                       && AllowedExtensions.Contains(ext)
                       && AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant());
            }
        }
        public class ApproveDisbursementDtoValidator : AbstractValidator<ApproveDisbursementDto>
        {
            public ApproveDisbursementDtoValidator()
            {
                RuleFor(x => x.FundingSource)
                    .IsInEnum()
                    .WithMessage("FundingSource must be either Sponsorship or NeedCategory.");
            }
        }
        public class RejectDisbursementDtoValidator : AbstractValidator<RejectDisbursementDto>
        {
            public RejectDisbursementDtoValidator()
            {
                RuleFor(x => x.Reason)
                    .NotEmpty().WithMessage("Rejection reason is required.")
                    .MaximumLength(500).WithMessage("Rejection reason cannot exceed 500 characters.");
            }
        }
    }
}
