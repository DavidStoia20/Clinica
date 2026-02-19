using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Clinica.Data;
using Clinica.Models;

namespace Clinica.Pages_Pacienti
{
    public class DeleteModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public DeleteModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pacienti Pacienti { get; set; } = default!;

        public List<Appointment> RelatedAppointments { get; set; } = new List<Appointment>();

        public bool HasAppointments { get; set; }

        [BindProperty]
        public bool DeleteAppointments { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacienti = await _context.Pacienti.FirstOrDefaultAsync(m => m.PacientiId == id);

            if (pacienti == null)
            {
                return NotFound();
            }

            Pacienti = pacienti;

            // Check for related appointments
            RelatedAppointments = await _context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialization)
                .Where(a => a.PacientId == id)
                .OrderByDescending(a => a.DataProgramare)
                .ToListAsync();

            HasAppointments = RelatedAppointments.Any();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacienti = await _context.Pacienti.FindAsync(id);
            if (pacienti == null)
            {
                return NotFound();
            }

            try
            {
                // Check for related appointments
                var relatedAppointments = await _context.Appointments
                    .Where(a => a.PacientId == id)
                    .ToListAsync();

                if (relatedAppointments.Any())
                {
                    if (DeleteAppointments)
                    {
                        // Delete all related appointments first
                        _context.Appointments.RemoveRange(relatedAppointments);
                        TempData["SuccessMessage"] = $"Deleted patient '{pacienti.Nume}' and {relatedAppointments.Count} related appointment(s).";
                    }
                    else
                    {
                        // Don't delete if user hasn't confirmed deletion of appointments
                        TempData["ErrorMessage"] = $"Cannot delete patient '{pacienti.Nume}' because they have {relatedAppointments.Count} appointment(s). Please check the option to delete appointments or cancel the appointments first.";
                        return RedirectToPage("./Delete", new { id = id });
                    }
                }
                else
                {
                    TempData["SuccessMessage"] = $"Successfully deleted patient '{pacienti.Nume}'.";
                }

                // Delete the patient
                _context.Pacienti.Remove(pacienti);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while deleting the patient: {ex.Message}";
                return RedirectToPage("./Delete", new { id = id });
            }

            return RedirectToPage("./Index");
        }
    }
}

