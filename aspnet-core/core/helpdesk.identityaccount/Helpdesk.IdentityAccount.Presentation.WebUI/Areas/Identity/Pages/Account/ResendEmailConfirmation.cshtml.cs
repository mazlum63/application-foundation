

using Helpdesk.Base.Domain.Attributes;
using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResendEmailConfirmationModel(
        UserManager<ApplicationUser> userManager,
        IEmailAppService emailManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [HelpdeskRequired]
            [HelpdeskEmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await userManager.FindByEmailAsync(Input.Email);

            var info = localizer["IdentityAccount__BEOnly:ResendEmailConfirmation:Message"];
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, info.Value);

                return Page();
            }

            await emailManager.SendEmailConfirmationTokenAsync(user);

            ModelState.AddModelError(string.Empty, info.Value);

            return Page();
        }
    }
}
