using FluentValidation;
using KafalaHub.Core.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators
{
    public class ChangePasswordRequestDtoValidator : AbstractValidator<ChangePasswordRequestDto>
    {
        public ChangePasswordRequestDtoValidator() 
        {
            RuleFor(x => x.CurrentPassword).NotEmpty();
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8);
            RuleFor(x => x).Must(x => x.NewPassword != x.CurrentPassword).WithMessage("New password must be different from the current password");
        }
    }
}
