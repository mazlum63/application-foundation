#nullable disable

using Helpdesk.Base.Domain.Attributes;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class ResetPasswordModel(
        UserManager<ApplicationUser> userManager,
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

            [HelpdeskRequired]
            [HelpdeskStringLength(100, MinimumLength = 6)]
            [HelpdeskDataType(DataType.Password)]
            public string Password { get; set; }

            [HelpdeskDataType(DataType.Password)]
            [HelpdeskCompare("Password")]
            public string ConfirmPassword { get; set; }

            [HelpdeskRequired]
            public string Code { get; set; }

        }

        public IActionResult OnGet(string code = null)
        {
            if (code is null)
                return BadRequest(localizer["IdentityAccount__BEOnly:ResetPassword:Error:CodeRequired"]);

            else
            {
                Input = new InputModel
                {
                    Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                };

                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await userManager.FindByEmailAsync(Input.Email);
            if (user is null)
                // Don't reveal that the user does not exist
                return RedirectToPage("./ResetPasswordConfirmation");

            var result = await userManager.ResetPasswordAsync(user, Input.Code, Input.Password);

            if (result.Succeeded)
                return RedirectToPage("./ResetPasswordConfirmation");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }
    }
}
