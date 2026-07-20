#nullable disable

using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace Helpdesk.IdentityAccount.Presentation.WebUI.Areas.Identity.Pages.Account
{
    public class AccessDeniedModel(
        IStringLocalizer localizer
        ) : PageModel
    {
        public readonly IStringLocalizer localizer = localizer;

        public void OnGet()
        {
        }
    }
}
