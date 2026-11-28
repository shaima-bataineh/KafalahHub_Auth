using FluentValidation;
using FluentValidation.Validators;
using KafalaHub.Core.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Validators
{
    public class AssignRoleRequestDtoValidator : AbstractValidator<AssignRoleRequestDto>
    {
        public AssignRoleRequestDtoValidator() 
        {
            RuleFor(x => x.Role).NotEmpty();
        }
    }
}
