using Clinica.Data;
using Clinica.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clinica.Pages
{
    public class BasePageModel : PageModel
    {
        protected readonly UserManager<User> _userManager;

        public BasePageModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        /// <summary>
        /// Sets common ViewData properties that can be used across all pages
        /// </summary>
        protected async Task SetCommonViewDataAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    ViewData["UserName"] = user.UserName;
                    ViewData["UserEmail"] = user.Email;

                    // Use the custom Role property instead of GetRolesAsync
                    ViewData["UserRole"] = user.Role ?? "utilizator";
                }
            }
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

            // Check if user has Admin role using custom Role property
            return user.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
        }
    }
}

