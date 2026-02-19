using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Clinica.Models;

namespace Clinica.Pages
{
    public class IndexModel : BasePageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly UserManager<User> _userManager; // Add this line

        public string UserRole { get; set; } = string.Empty;
        public string WelcomeMessage { get; set; } = string.Empty;

        public IndexModel(ILogger<IndexModel> logger, UserManager<User> userManager) : base(userManager)
        {
            _logger = logger;
            _userManager = userManager; // Initialize the private field
        }

        public async Task OnGetAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User); // Use the private field here
                UserRole = user?.Role ?? "utilizator";

                WelcomeMessage = UserRole == "admin"
                    ? "Welcome Administrator! You have full access to all clinic management features."
                    : "Welcome! You are viewing the Clinica information page.";
            }
            else
            {
                WelcomeMessage = "Welcome to Clinica! Please log in to access your account.";
            }
        }
    }
}
