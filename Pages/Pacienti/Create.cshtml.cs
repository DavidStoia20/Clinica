using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Clinica.Data;
using Clinica.Models;

namespace Clinica.Pages_Pacienti
{
    public class CreateModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public CreateModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Pacienti Pacienti { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Pacienti.Add(Pacienti);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
