using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class CreateNeedCategoryDtoValidator : AbstractValidator<CreateNeedCategoryDto>
    {
        public CreateNeedCategoryDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);

            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
