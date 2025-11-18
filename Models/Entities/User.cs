using E_commerce.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace E_commerce.Models.Entities
{
    public class User : IdentityUser<Guid>
    {
        [Required]
        [MinLength(2)]
        [StringLength(50)]
        public string Name { get; set; } = "";


    }
}
