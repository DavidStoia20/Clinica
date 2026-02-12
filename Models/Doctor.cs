using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required]
        public string Nume { get; set; }

        public int SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
    }
}
