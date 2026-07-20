using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.JsonLocalization.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.JsonLocalization.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalizationController : ControllerBase
    {
        private readonly IJsonLocalizationManager localizationManager;

        public LocalizationController(IJsonLocalizationManager localizationManager)
        {
            this.localizationManager = localizationManager;
        }

        [HttpGet("{culture}")]
        public ActionResult<Result<List<LocalizationInfo>>> GetLocalizationStrings(string culture)
        {
            var result = localizationManager.GetUIStrings(culture);

            return result.ToActionResult();
        }
    }
}
