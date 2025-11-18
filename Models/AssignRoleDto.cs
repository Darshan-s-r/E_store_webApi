using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class AssignRoleDto
    {
        [EmailAddress]
        public string email { get; set; }
        public string Role { get; set; }
    }
}
