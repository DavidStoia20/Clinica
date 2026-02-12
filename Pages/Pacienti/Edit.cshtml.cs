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

namespace Clinica.Pages_Pacienti
{
    public class EditModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public EditModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pacienti Pacienti { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacienti =  await _context.Pacienti.FirstOrDefaultAsync(m => m.PacientiId == id);
            if (pacienti == null)
            {
                return NotFound();
            }
            Pacienti = pacienti;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Pacienti).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PacientiExists(Pacienti.PacientiId))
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

        private bool PacientiExists(int id)
        {
            return _context.Pacienti.Any(e => e.PacientiId == id);
        }
    }
}
