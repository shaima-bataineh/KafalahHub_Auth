using FluentValidation;
using KafalaHub.Core.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators
{
    public class UpdateProfileRequestDtoValidator : AbstractValidator<UpdateProfileRequestDto>
    {
        public UpdateProfileRequestDtoValidator() 
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20).MustBeValidPhone();
        }
    }
}
