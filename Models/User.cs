using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Clinica.Models
{
    public class User : IdentityUser
    {
        [Required]
        public string Role { get; set; } = "utilizator";
    }
}
