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

namespace Clinica.Pages_Doctors
{
    public class IndexModel : BasePageModel
    {
        private readonly Clinica.Data.ApplicationDbContext _context;

        public IndexModel(Clinica.Data.ApplicationDbContext context, UserManager<User> userManager)
            : base(userManager)
        {
            _context = context;
        }

        public IList<Doctor> Doctor { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Doctor = await _context.Doctors
                .Include(d => d.Specialization).ToListAsync();
        }
    }
}
