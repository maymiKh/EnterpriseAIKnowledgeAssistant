namespace EnterpriseAI.Api.DTOs
{
    public record ChatMessageResponse(
        Guid Id,
        string Role,
        string Content,
        DateTime CreatedAt
    );
}
