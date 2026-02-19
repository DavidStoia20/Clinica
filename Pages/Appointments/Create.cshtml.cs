using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clinica.Data;
using Clinica.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Clinica.Pages;

namespace Clinica.Pages_Appointments
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger, UserManager<User> userManager)
            : base(userManager)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = new Appointment();

        [BindProperty]
        [Required(ErrorMessage = "Your name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string PatientName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Phone number must be exactly 10 digits")]
        public string PatientPhone { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Specialization is required")]
        public int SelectedSpecializationId { get; set; }

        // AJAX handler to get doctors by specialization
        public async Task<IActionResult> OnGetDoctorsBySpecializationAsync(int specializationId)
        {
            try
            {
                var doctors = await _context.Doctors
                    .Where(d => d.SpecializationId == specializationId)
                    .Select(d => new { d.DoctorId, d.Nume })
                    .ToListAsync();

                _logger.LogInformation("Found {DoctorCount} doctors for specialization {SpecializationId}",
                    doctors.Count, specializationId);

                return new JsonResult(doctors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctors for specialization {SpecializationId}", specializationId);
                return new JsonResult(new { error = "Failed to fetch doctors" });
            }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await SetCommonViewDataAsync();
            await LoadDropdownDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("OnPostAsync called. ModelState.IsValid: {IsValid}", ModelState.IsValid);

            await SetCommonViewDataAsync();
            var userRole = ViewData["UserRole"]?.ToString();

            // For utilizator role, handle PatientName and PatientPhone instead of PacientId
            if (string.Equals(userRole, "utilizator", StringComparison.OrdinalIgnoreCase))
            {
                // Remove validation for PacientId since we're using PatientName
                ModelState.Remove("Appointment.PacientId");

                if (string.IsNullOrWhiteSpace(PatientName))
                {
                    ModelState.AddModelError(nameof(PatientName), "Your name is required");
                }

                if (string.IsNullOrWhiteSpace(PatientPhone))
                {
                    ModelState.AddModelError(nameof(PatientPhone), "Phone number is required");
                }
                else
                {
                    // Additional server-side validation for phone number
                    var phoneRegex = new Regex(@"^\d{10}$");
                    if (!phoneRegex.IsMatch(PatientPhone))
                    {
                        ModelState.AddModelError(nameof(PatientPhone), "Phone number must be exactly 10 digits");
                    }
                }

                // Create or find patient by name for utilizator role
                if (!string.IsNullOrWhiteSpace(PatientName) && !string.IsNullOrWhiteSpace(PatientPhone))
                {
                    var existingPatient = await _context.Pacienti
                        .FirstOrDefaultAsync(p => p.Nume.ToLower() == PatientName.Trim().ToLower());

                    if (existingPatient == null)
                    {
                        // Create new patient
                        var newPatient = new Pacienti
                        {
                            Nume = PatientName.Trim(),
                            Telefon = PatientPhone.Trim()
                        };
                        _context.Pacienti.Add(newPatient);
                        await _context.SaveChangesAsync();
                        Appointment.PacientId = newPatient.PacientiId;
                        _logger.LogInformation("Created new patient: {PatientName} with phone: {Phone}", PatientName, PatientPhone);
                    }
                    else
                    {
                        // Update existing patient's phone number if provided
                        existingPatient.Telefon = PatientPhone.Trim();
                        await _context.SaveChangesAsync();
                        Appointment.PacientId = existingPatient.PacientiId;
                        _logger.LogInformation("Updated phone number for existing patient: {PatientName}", PatientName);
                    }
                }
            }

            // Validate that selected doctor belongs to selected specialization
            if (SelectedSpecializationId > 0 && Appointment.DoctorId > 0)
            {
                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(d => d.DoctorId == Appointment.DoctorId);

                if (doctor != null && doctor.SpecializationId != SelectedSpecializationId)
                {
                    ModelState.AddModelError("Appointment.DoctorId", "Selected doctor does not belong to the selected specialization");
                }
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is not valid. Errors:");
                foreach (var kvp in ModelState)
                {
                    if (kvp.Value.Errors.Count > 0)
                    {
                        foreach (var error in kvp.Value.Errors)
                        {
                            _logger.LogWarning("Key: {Key}, Error: {Error}", kvp.Key, error.ErrorMessage);
                        }
                    }
                }
                await LoadDropdownDataAsync();
                return Page();
            }

            // Validate that the related entities exist
            var patientExists = await _context.Pacienti.AnyAsync(p => p.PacientiId == Appointment.PacientId);
            var doctorExists = await _context.Doctors.AnyAsync(d => d.DoctorId == Appointment.DoctorId);
            var specializationExists = await _context.Specializations.AnyAsync(s => s.SpecializationId == SelectedSpecializationId);

            if (!patientExists)
            {
                _logger.LogError("Patient with ID {PacientId} does not exist", Appointment.PacientId);
                ModelState.AddModelError("Appointment.PacientId", "Selected patient does not exist");
                await LoadDropdownDataAsync();
                return Page();
            }

            if (!doctorExists)
            {
                _logger.LogError("Doctor with ID {DoctorId} does not exist", Appointment.DoctorId);
                ModelState.AddModelError("Appointment.DoctorId", "Selected doctor does not exist");
                await LoadDropdownDataAsync();
                return Page();
            }

            if (!specializationExists)
            {
                _logger.LogError("Specialization with ID {SpecializationId} does not exist", SelectedSpecializationId);
                ModelState.AddModelError(nameof(SelectedSpecializationId), "Selected specialization does not exist");
                await LoadDropdownDataAsync();
                return Page();
            }

            try
            {
                // Set the CreatedByUserId to track which user created this appointment
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null)
                {
                    Appointment.CreatedByUserId = currentUser.Id;
                    _logger.LogInformation("Setting CreatedByUserId to {UserId} for user {UserEmail}", currentUser.Id, currentUser.Email);
                }

                _context.Appointments.Add(Appointment);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Appointment for Patient {PacientId} with Doctor {DoctorId} saved successfully by user {UserId}",
                    Appointment.PacientId, Appointment.DoctorId, currentUser?.Id);
                return RedirectToPage("/Appointments/Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving appointment. Full exception: {Message}\nInner Exception: {InnerException}\nStack Trace: {StackTrace}",
                    ex.Message, ex.InnerException?.Message, ex.StackTrace);

                ModelState.AddModelError(string.Empty, $"An error occurred while saving the appointment: {ex.Message}");
                await LoadDropdownDataAsync();
                return Page();
            }
        }

        private async Task LoadDropdownDataAsync()
        {
            var patients = await _context.Pacienti.ToListAsync();
            var specializations = await _context.Specializations.ToListAsync();

            ViewData["PacientId"] = new SelectList(patients, "PacientiId", "Nume");
            ViewData["SpecializationId"] = new SelectList(specializations, "SpecializationId", "Nume");

            _logger.LogInformation("Loaded {SpecializationCount} specializations", specializations.Count);
        }
    }
}
