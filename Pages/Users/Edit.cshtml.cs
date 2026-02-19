using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinica.Data;
using Clinica.Models;

namespace Clinica.Pages_Users
{
    public class EditModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public EditModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User User { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            User = user;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Find the existing user in the database
            var existingUser = await _context.Users.FindAsync(User.Id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Update only the properties that should be editable
            existingUser.Email = User.Email;
            existingUser.UserName = User.Email; // Keep username in sync with email
            existingUser.Role = User.Role;

            // Mark only the specific properties as modified
            _context.Entry(existingUser).Property(x => x.Email).IsModified = true;
            _context.Entry(existingUser).Property(x => x.UserName).IsModified = true;
            _context.Entry(existingUser).Property(x => x.Role).IsModified = true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(User.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool UserExists(string id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
