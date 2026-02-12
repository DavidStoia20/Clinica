using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; }
    }
}
