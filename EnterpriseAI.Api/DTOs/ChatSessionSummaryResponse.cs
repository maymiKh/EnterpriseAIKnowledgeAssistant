namespace EnterpriseAI.Api.DTOs
{
    public record ChatSessionSummaryResponse(
        Guid Id,
        string Title,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int MessageCount
    );
}
