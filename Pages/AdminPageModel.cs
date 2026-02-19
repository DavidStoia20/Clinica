using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Clinica.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Clinica.Pages
{
    public abstract class AdminPageModel : PageModel
    {
        private readonly UserManager<User> _userManager;

        protected AdminPageModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            if (!await IsAdminAsync())
            {
                context.Result = RedirectToPage("/Index");
                return;
            }

            await next();
        }

        protected async Task<bool> IsAdminAsync()
        {
            if (!User.Identity.IsAuthenticated)
                return false;

            var user = await _userManager.GetUserAsync(User);
            return user?.Role == "admin";
        }

        protected async Task SetUserRoleInViewData()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                ViewData["UserRole"] = user?.Role ?? "utilizator";
            }
        }
    }
}
