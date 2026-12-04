using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using KafalaHub.Core.DTOs.Users;

namespace KafalaHub.Core.Validators
{
    public class CreateUserRequestDtoValidator : AbstractValidator<CreateUserRequestDto>
    {
        private static readonly string[] AllowedRoles = ["CaseOfficer", "Admin"];
        public CreateUserRequestDtoValidator() 
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20).MustBeValidPhone();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
            RuleFor(x => x.Role)
                .NotEmpty()
                .Must(r => AllowedRoles.Contains(r))
                .WithMessage("Role must be CaseOfficer or Admin.");
        }
    }
}
