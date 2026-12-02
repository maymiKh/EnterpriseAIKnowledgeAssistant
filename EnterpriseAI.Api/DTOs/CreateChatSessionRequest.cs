using System.ComponentModel.DataAnnotations;

namespace EnterpriseAI.Api.DTOs
{
    public class CreateChatSessionRequest
    {
        [MaxLength(200)]
        public string Title { get; set; } = "New conversation";
    }
}
