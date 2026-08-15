using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string? Username { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        [PasswordPropertyText]
        public string? Password { get; set; }
    }
}
