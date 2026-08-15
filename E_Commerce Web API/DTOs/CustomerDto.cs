using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class CustomerDto
    {
        [Required]
        [StringLength(20)]
        public string? Name { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        [Required]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }
        [Required]
        [StringLength(50)]
        public string? Address { get; set; }
    }
}
