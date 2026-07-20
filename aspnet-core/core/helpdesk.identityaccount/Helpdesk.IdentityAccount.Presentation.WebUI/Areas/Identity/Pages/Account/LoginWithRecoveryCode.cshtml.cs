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
    public class LoginWithRecoveryCodeModel(
        SignInManager<ApplicationUser> signInManager,
        ILogger<LoginWithRecoveryCodeModel> logger,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [BindProperty]
            [HelpdeskRequired]
            [HelpdeskDataType(DataType.Text)]
            public string RecoveryCode { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string returnUrl = null)
        {
            // Ensure the user has gone through the username & password screen first
            var user = await signInManager.GetTwoFactorAuthenticationUserAsync();

            if (user is null)
            {
                string error = localizer["IdentityAccount__BEOnly:LoginWith2fa:Error:2FAUserNotLoad"];
                return new HelpdeskBadRequestResult(error).ToIActionResult();
            }

            ReturnUrl = returnUrl ?? Url.Content("~/");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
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

            string recoveryCode = Input.RecoveryCode.Replace(" ", string.Empty);

            var result = await signInManager.TwoFactorRecoveryCodeSignInAsync(recoveryCode);

            if (result.Succeeded)
            {
                ReturnUrl ??= $"http://localhost:4200/";

                return Redirect(ReturnUrl);
            }

            if (result.IsLockedOut)
            {
                logger.LogWarning("User account locked out.");

                return RedirectToPage("./Lockout", new { ReturnUrl });
            }

            else
            {
                var error = localizer["IdentityAccount__BEOnly:LoginWithRecoveryCode:Error:InvalidCode"];
                logger.LogWarning("Invalid recovery code entered for user with ID '{UserId}' ", user.Id);
                ModelState.AddModelError(string.Empty, error.Value);

                return Page();
            }
        }
    }
}
