using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Specialization
    {
        public int SpecializationId { get; set; }

        [Required]
        public string Nume { get; set; }
    }
}
