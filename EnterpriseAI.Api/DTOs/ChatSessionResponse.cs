namespace EnterpriseAI.Api.DTOs
{
    public record ChatSessionResponse(
        Guid Id,
        string Title,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        IReadOnlyList<ChatMessageResponse> Messages
    );
}
