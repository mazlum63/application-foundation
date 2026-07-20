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
    public class ConfirmEmailModel(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public IStringLocalizer localizer = localizer;

        [TempData]
        public string StatusMessage { get; set; }
        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId is null || code is null)
                StatusMessage = localizer["IdentityAccount__BEOnly:ConfirmEmail:StatusMessage"];

            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                var localizedString = localizer["IdentityAccount__BEOnly:ConfirmEmail:NotFound", userId];
                return NotFound(localizedString.Value);
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await userManager.ConfirmEmailAsync(user, code);
            StatusMessage = result.Succeeded ? localizer["IdentityAccount__BEOnly:ConfirmEmail:Succeeded"] : localizer["IdentityAccount__BEOnly:ConfirmEmail:Error"];

            return Page();
        }
    }
}
