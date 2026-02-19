using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Clinica.Data;
using Clinica.Models;
using Microsoft.AspNetCore.Identity;
using Clinica.Pages;

namespace Clinica.Pages_Appointments
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context, UserManager<User> userManager)
            : base(userManager)
        {
            _context = context;
        }

        public IList<Appointment> Appointment { get; set; } = default!;
        public IList<Appointment> UserAppointments { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await SetCommonViewDataAsync(); // Set user role and other common data

            var user = await _userManager.GetUserAsync(User);
            var userRole = ViewData["UserRole"]?.ToString();

            if (string.Equals(userRole, "utilizator", StringComparison.OrdinalIgnoreCase) && user != null)
            {
                // For utilizator role, get appointments created by this specific user
                UserAppointments = await _context.Appointments
                    .Include(a => a.Doctor)
                    .ThenInclude(d => d.Specialization)
                    .Include(a => a.Pacienti)
                    .Where(a => a.CreatedByUserId == user.Id)
                    .OrderByDescending(a => a.DataProgramare)
                    .ToListAsync();

                // Log for debugging
                var appointmentCount = UserAppointments.Count;
                Console.WriteLine($"Found {appointmentCount} appointments for user {user.Email} with ID {user.Id}");
            }
            else if (string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                // For admin role, show all appointments from ALL users
                Appointment = await _context.Appointments
                    .Include(a => a.Doctor)
                    .ThenInclude(d => d.Specialization)
                    .Include(a => a.Pacienti)
                    .Include(a => a.CreatedByUser) // Include the user who created the appointment
                    .OrderByDescending(a => a.DataProgramare)
                    .ToListAsync();

                // Log for debugging
                var totalAppointmentCount = Appointment.Count;
                Console.WriteLine($"Admin view: Found {totalAppointmentCount} total appointments from all users");
            }
            else
            {
                // Fallback - no appointments for unauthorized users
                UserAppointments = new List<Appointment>();
                Appointment = new List<Appointment>();
                Console.WriteLine($"No appointments loaded for user role: {userRole ?? "null"}");
            }
        }
    }
}


