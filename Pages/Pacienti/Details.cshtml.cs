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
    public class DetailsModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public DetailsModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Pacienti Pacienti { get; set; } = default!;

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
            else
            {
                Pacienti = pacienti;
            }
            return Page();
        }
    }
}
