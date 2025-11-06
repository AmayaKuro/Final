using System.ComponentModel.DataAnnotations;

namespace Backend.Controllers.ViewModel
{
    public class LoginRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
    public class GoogleRequest
    {
        [Required]
        public string IdToken { get; set; }
    }
}
