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
    public class IndexModel : PageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public IndexModel(Clinica.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Specialization> Specialization { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Specialization = await _context.Specializations.ToListAsync();
        }
    }
}
