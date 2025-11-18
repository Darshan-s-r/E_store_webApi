using E_commerce.Attributes;
using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class UserDto
    {
        [Required]
        [MinLength(2)]
        [StringLength(50)]
        public string name { get; set; } = "";
        public string email { get; set; } = "";
        public string password { get; set; } = "";

    }
}
