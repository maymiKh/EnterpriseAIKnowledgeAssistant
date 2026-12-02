using System.ComponentModel.DataAnnotations;

namespace EnterpriseAI.Api.DTOs
{
    public class AddChatMessageRequest
    {
        [Required]
        [MinLength(1)]
        public string Content { get; set; } = string.Empty;
    }
}
