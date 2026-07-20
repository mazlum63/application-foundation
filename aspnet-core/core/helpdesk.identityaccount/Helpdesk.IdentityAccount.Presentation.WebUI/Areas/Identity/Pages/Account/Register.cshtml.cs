#nullable disable

using Helpdesk.Base.Domain.Attributes;
using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailAppService emailManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [HelpdeskStringLength(100, MinimumLength = 2)]
            public string Name { get; set; }

            [HelpdeskStringLength(100, MinimumLength = 2)]
            public string Surname { get; set; }

            [HelpdeskRequired]
            [HelpdeskStringLength(100, MinimumLength = 6)]
            public string UserName { get; set; }

            [HelpdeskRequired]
            [HelpdeskEmailAddress]
            public string Email { get; set; }

            [HelpdeskRequired]
            [HelpdeskStringLength(100, MinimumLength = 6)]
            [HelpdeskDataType(DataType.Password)]
            public string Password { get; set; }

            [HelpdeskDataType(DataType.Password)]
            [HelpdeskCompare("Password")]
            public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
            ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
            ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                ApplicationUser user = new(Input.Name, Input.Surname)
                {
                    Email = Input.Email,
                    UserName = Input.UserName

                };

                var result = await userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    logger.LogInformation("User created a new account with password.");
                    await emailManager.SendEmailConfirmationTokenAsync(user);

                    return RedirectToPage("RegisterConfirmation", new { ReturnUrl });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
