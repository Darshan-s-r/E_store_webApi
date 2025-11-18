using E_commerce.Attributes;
using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class LogInDto
    {
        [Required]
        [EmailAddress]
        public string email { get; set; } = "";
        [Required]
        [StrongPassword]
        public string password { get; set; } = "";
    }
}
