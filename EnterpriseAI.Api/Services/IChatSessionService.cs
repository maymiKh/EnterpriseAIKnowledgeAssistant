using EnterpriseAI.Api.DTOs;

namespace EnterpriseAI.Api.Services
{
    public interface IChatSessionService
    {
        Task<ChatSessionResponse> CreateSessionAsync(
            string title,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<ChatSessionSummaryResponse>> GetAllSessionsAsync(
            CancellationToken cancellationToken);

        Task<ChatSessionResponse?> GetSessionByIdAsync(
            Guid sessionId,
            CancellationToken cancellationToken);

        Task<ChatMessageResponse?> AddUserMessageAsync(
            Guid sessionId,
            string content,
            CancellationToken cancellationToken);

        Task<bool> DeleteSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken);
    }
}
