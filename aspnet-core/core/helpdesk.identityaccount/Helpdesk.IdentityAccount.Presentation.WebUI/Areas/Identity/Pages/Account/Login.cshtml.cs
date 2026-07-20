#nullable disable

using Helpdesk.Base.Domain.Attributes;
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
    public class LoginModel(
        SignInManager<ApplicationUser> signInManager,
        ILogger<LoginModel> logger,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        private const int MaxInvalidLogin = 5;
        private const int LockoutHour = 24;
        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }


        public class InputModel
        {

            [HelpdeskRequired]
            [HelpdeskEmailAddress]
            public string Email { get; set; }

            [HelpdeskRequired]
            [HelpdeskDataType(DataType.Password)]
            public string Password { get; set; }

            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(Input.Email);

                if (user is null)
                {
                    var error = localizer["IdentityAccount__BEOnly:Login:Error:InvalidInput"];
                    ModelState.AddModelError(string.Empty, error.Value);
                    logger.LogInformation("Invalid login attempt.");

                    return Page();
                }

                if (user.EmailConfirmed == false)
                {
                    var error = localizer["IdentityAccount__BEOnly:Login:Error:EmailConfirm"];
                    ModelState.AddModelError(string.Empty, error.Value);
                    logger.LogInformation("User has not confirmed their email address.");

                    return Page();
                }

                var result = await signInManager.PasswordSignInAsync(user, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    returnUrl ??= $"http://localhost:4200/";

                    return Redirect(returnUrl);

                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl, Input.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    var error = localizer["IdentityAccount__BEOnly:Login:Error:LockedOut"];
                    ModelState.AddModelError(string.Empty, error.Value);
                    logger.LogWarning("User account locked out.");

                    return RedirectToPage("./Lockout", new { ReturnUrl });
                }

                else
                {
                    logger.LogWarning("Invalid login attempt.");
                    user.AccessFailedCount++;
                    await userManager.UpdateAsync(user);
                    int failedCount = await userManager.GetAccessFailedCountAsync(user);
                    var errorAccessFailed = localizer["IdentityAccount__BEOnly:Login:Error:AccessFailed", MaxInvalidLogin - failedCount];
                    ModelState.AddModelError(string.Empty, errorAccessFailed.Value);

                    if (user.AccessFailedCount >= MaxInvalidLogin)
                    {
                        await userManager.SetLockoutEndDateAsync(user, DateTime.UtcNow.AddHours(LockoutHour));
                        var errorLocked = localizer["IdentityAccount__BEOnly:Login:Error:LockedForOneDay", LockoutHour];
                        ModelState.AddModelError(string.Empty, errorLocked.Value);
                    }

                    return Page();
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}