#nullable disable

using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class LogoutModel(
        SignInManager<ApplicationUser> signInManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        public async Task<IActionResult> OnGetAsync()
        {
            await signInManager.SignOutAsync();

            return Redirect("http://localhost:4200/");
        }

        public async Task<IActionResult> OnPost()
        {
            await signInManager.SignOutAsync();
            return Redirect("http://localhost:4200/");
        }
    }
}
