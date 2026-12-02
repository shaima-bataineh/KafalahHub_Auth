using FluentValidation;
using KafalaHub.Core.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators
{
    public class RegisterRequestDtoValidator : AbstractValidator<RegisterRequestDto>
    {
        public RegisterRequestDtoValidator() 
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20).MustBeValidPhone();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);


        }
    }
}
