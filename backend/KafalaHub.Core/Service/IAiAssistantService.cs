using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Service
{
    public interface IAiAssistantService
    {
        Task<ChatResponseDto> AskAsync(ChatRequestDto request, int? userId, string? role, CancellationToken ct = default);
    }
}
