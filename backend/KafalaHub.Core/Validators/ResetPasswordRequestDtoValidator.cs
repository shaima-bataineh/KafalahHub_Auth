using FluentValidation;
using KafalaHub.Core.DTOs.Auth;

namespace KafalaHub.Core.Validators
{
    public class ResetPasswordRequestDtoValidator : AbstractValidator<ResetPasswordRequestDto>
    {
        public ResetPasswordRequestDtoValidator()
        {
            RuleFor(x => x.Token).NotEmpty().MaximumLength(200);
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8);
            RuleFor(x => x.ConfirmPassword).NotEmpty().Equal(x => x.NewPassword)
                .WithMessage("Confirm password must match the new password.");
        }
    }
}