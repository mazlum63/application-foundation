#nullable disable

using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

#nullable disable

using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel(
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
        public IActionResult OnGet() => Page();
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(Input.Email);
                if (user is null || !await userManager.IsEmailConfirmedAsync(user))
                {
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }
                await emailManager.SendForgotPasswordEmailAsync(user);

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}
