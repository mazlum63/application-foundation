#nullable disable

using Helpdesk.Base.Domain.Attributes;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ExternalLoginModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<ExternalLoginModel> logger,
        IStringLocalizer localizer
        ) : PageModel
    {
        private readonly SignInManager<ApplicationUser> signInManager = signInManager;
        private readonly UserManager<ApplicationUser> userManager = userManager;
        private readonly ILogger<ExternalLoginModel> logger = logger;
        public readonly IStringLocalizer localizer = localizer;


        [BindProperty]
        public InputModel Input { get; set; }

        public string ProviderDisplayName { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [HelpdeskRequired]
            [HelpdeskEmailAddress]
            public string Email { get; set; }
        }

        //public IActionResult OnGet() => RedirectToPage("./Login");
        public IActionResult OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            return Page();
        }

        //public IActionResult OnPost(string provider, string returnUrl = null)
        //{
        //    // Request a redirect to the external login provider.
        //    var redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });
        //    var properties = this.signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        //    return new ChallengeResult(provider, properties);
        //}

        public async Task<IActionResult> OnGetCallbackAsync(string returnUrl = null, string remoteError = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (remoteError != null)
            {
                ErrorMessage = localizer["IdentityAccount__BEOnly:ExternalLogin:Error:ExternalProvider", remoteError];
                return RedirectToPage("./Login", new { ReturnUrl });
            }
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = localizer["IdentityAccount__BEOnly:ExternalLogin:Error:LoginInfo"];
                return RedirectToPage("./Login", new { ReturnUrl });
            }

            // Sign in the user with this external login provider if the user already has a login.
            var result = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                logger.LogInformation("{Name} logged in with {LoginProvider} provider.", info.Principal.Identity.Name, info.LoginProvider);
                return LocalRedirect(ReturnUrl);
            }
            if (result.IsLockedOut)
            {
                return RedirectToPage("./Lockout", new { ReturnUrl });
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.

                ProviderDisplayName = info.ProviderDisplayName;
                if (info.Principal.HasClaim(c => c.Type == ClaimTypes.Email))
                {
                    Input = new InputModel
                    {
                        Email = info.Principal.FindFirstValue(ClaimTypes.Email)
                    };
                }
                return Page();
            }
        }

        public async Task<IActionResult> OnPostConfirmationAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
            // Get the information about the user from the external login provider
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = localizer["IdentityAccount__BEOnly:ExternalLogin:Error:LoginInfoConfirm"];
                return RedirectToPage("./Login", new { ReturnUrl });
            }

            if (ModelState.IsValid)
            {
                ApplicationUser user = new(null, null);

                var result = await userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await userManager.AddLoginAsync(user, info);
                    if (result.Succeeded)
                    {
                        logger.LogInformation("User created an account using {Name} provider.", info.LoginProvider);

                        var userId = await userManager.GetUserIdAsync(user);
                        var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
                        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                        var callbackUrl = Url.Page(
                            "/Account/ConfirmEmail",
                            pageHandler: null,
                            values: new { area = "Identity", userId, code },
                            protocol: Request.Scheme);

                        //await this.userManagementService.SendRazorEmailConfirmationTokenAsync(user);

                        // If account confirmation is required, we need to show the link if we don't have a real email sender
                        if (userManager.Options.SignIn.RequireConfirmedAccount)
                        {
                            return RedirectToPage("./RegisterConfirmation", new { Input.Email, ReturnUrl });
                        }

                        await signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
                        return LocalRedirect(ReturnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ProviderDisplayName = info.ProviderDisplayName;

            return Page();
        }
    }
}
