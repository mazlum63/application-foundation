#nullable disable

using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using System.Text;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class ConfirmEmailChangeModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string email, string code)
        {
            if (userId is null || email is null || code is null)
                return RedirectToPage("./Login");

            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                var localizedString = localizer["IdentityAccount__BEOnly:ConfirmEmailChange:NotFound", userId];
                return NotFound(localizedString.Value);
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await userManager.ChangeEmailAsync(user, email, code);

            if (!result.Succeeded)
            {
                StatusMessage = localizer["IdentityAccount__BEOnly:ConfirmEmailChange:Error"];

                return Page();
            }

            await signInManager.RefreshSignInAsync(user);
            StatusMessage = localizer["IdentityAccount__BEOnly:ConfirmEmailChange:Succeeded"];

            return Page();
        }
    }
}
