using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Clinica.Data;
using Clinica.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Clinica.Pages;

namespace Clinica.Pages_Doctors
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
        public Doctor Doctor { get; set; } = new Doctor();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await IsAdminAsync())
            {
                return RedirectToPage("/Index");
            }

            await LoadSpecializations();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!await IsAdminAsync())
            {
                return RedirectToPage("/Index");
            }

            _logger.LogInformation("OnPostAsync called. ModelState.IsValid: {IsValid}", ModelState.IsValid);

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
                await LoadSpecializations();
                return Page();
            }

            try
            {
                _context.Doctors.Add(Doctor);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Doctor '{Nume}' saved successfully", Doctor.Nume);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving doctor");
                ModelState.AddModelError(string.Empty, "An error occurred while saving the doctor");
                await LoadSpecializations();
                return Page();
            }
        }

        private async Task LoadSpecializations()
        {
            var specializations = await _context.Specializations.ToListAsync();
            ViewData["SpecializationId"] = new SelectList(specializations, "SpecializationId", "Nume");
        }

        /// <summary>
        /// Checks if the current user has admin role
        /// </summary>
        /// <returns>True if user is admin, false otherwise</returns>
        protected async Task<bool> IsAdminAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
                return false;

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return false;

            // Check if user has Admin role
            var roles = await _userManager.GetRolesAsync(user);
            return roles.Contains("Admin");
        }
    }
}
