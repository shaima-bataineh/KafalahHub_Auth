using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class UpdateNeedCategoryDtoValidator : AbstractValidator<UpdateNeedCategoryDto>
    {
        public UpdateNeedCategoryDtoValidator()
            {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);

            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
