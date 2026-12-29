using FluentValidation;
using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Validators
{
    public class AiAssistantValidator : AbstractValidator<ChatRequestDto>
    {
        public AiAssistantValidator()
        {
            RuleFor(x => x.Message).NotEmpty().MaximumLength(500);

        }


    }
}
