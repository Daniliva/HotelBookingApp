using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class AuthResponseDto
    {
        [Display(Name = "Token")]
        public string Token { get; set; } = string.Empty;

        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;
    }
}