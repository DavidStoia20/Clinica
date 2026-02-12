using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Clinica.Data;
using Clinica.Models;

namespace Clinica.Pages_Specializations
{
    public class DetailsModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public DetailsModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Specialization Specialization { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var specialization = await _context.Specializations.FirstOrDefaultAsync(m => m.SpecializationId == id);
            if (specialization == null)
            {
                return NotFound();
            }
            else
            {
                Specialization = specialization;
            }
            return Page();
        }
    }
}
