#nullable disable

using Helpdesk.Base.Domain.Attributes;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.ExceptionHandling.Contract.ResultPattern.ProjectResults;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class LoginWith2faModel(
        SignInManager<ApplicationUser> signInManager,
        ILogger<LoginWith2faModel> logger,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        [BindProperty]
        public InputModel Input { get; set; }

        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [HelpdeskRequired]
            [HelpdeskStringLength(7, MinimumLength = 6)]
            [HelpdeskDataType(DataType.Text)]
            public string TwoFactorCode { get; set; }

            public bool RememberMachine { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(bool rememberMe, string returnUrl = null)
        {
            // Ensure the user has gone through the username & password screen first
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user is null)
            {
                string error = localizer["IdentityAccount__BEOnly:LoginWith2fa:Error:2FAUserNotLoad"];
                return new HelpdeskBadRequestResult(error).ToIActionResult();
            }

            ReturnUrl = returnUrl ?? Url.Content("~/");
            RememberMe = rememberMe;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(bool rememberMe, string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user is null)
            {
                string error = localizer["IdentityAccount__BEOnly:LoginWith2fa:Error:2FAUserNotLoad"];
                return new HelpdeskBadRequestResult(error).ToIActionResult();
            }


            var authenticatorCode = Input.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            var result = await signInManager.TwoFactorAuthenticatorSignInAsync(authenticatorCode, rememberMe, Input.RememberMachine);

            if (result.Succeeded)
            {
                returnUrl ??= $"http://localhost:4200/";
                return Redirect(ReturnUrl);
            }

            else if (result.IsLockedOut)
            {
                logger.LogWarning("User with ID '{UserId}' account locked out.", user.Id);

                return RedirectToPage("./Lockout", new { ReturnUrl });
            }

            else
            {
                var error = localizer["IdentityAccount__BEOnly:LoginWith2fa:Error:InvalidCode"];
                logger.LogWarning("Invalid authenticator code entered for user with ID '{UserId}'.", user.Id);
                ModelState.AddModelError(string.Empty, error.Value);

                return Page();
            }
        }
    }
}
