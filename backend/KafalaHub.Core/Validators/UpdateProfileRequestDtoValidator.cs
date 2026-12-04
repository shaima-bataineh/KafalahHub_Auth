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
            RuleFor(x => x)
                .Must(x => x.FullName is not null || x.PhoneNumber is not null)
                .WithMessage("Provide at least one field to update.");

            When(x => x.FullName is not null, () =>
                RuleFor(x => x.FullName!).NotEmpty().MaximumLength(100));

            When(x => x.PhoneNumber is not null, () =>
                RuleFor(x => x.PhoneNumber!).NotEmpty().MaximumLength(20).MustBeValidPhone());
        }
    }
}
