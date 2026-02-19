using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        public int SpecializationId { get; set; }

        public Specialization? Specialization { get; set; }
    }
}
