using System.ComponentModel.DataAnnotations;

namespace Clinica.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Patient is required")]
        public int PacientId { get; set; }
        public Pacienti? Pacienti { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        public DateTime DataProgramare { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = string.Empty;

        // Add UserId to track who created the appointment
        public string? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
    }
}
