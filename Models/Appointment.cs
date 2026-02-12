using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int PacientId { get; set; }
        public Pacienti Pacienti { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        [Required]
        public DateTime DataProgramare { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
