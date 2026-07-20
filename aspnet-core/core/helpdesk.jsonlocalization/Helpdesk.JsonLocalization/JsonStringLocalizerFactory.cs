using Helpdesk.JsonLocalization.Contract;
using Microsoft.Extensions.Localization;

namespace Helpdesk.JsonLocalization;

public class JsonStringLocalizerFactory : IStringLocalizerFactory
{
    private readonly IJsonLocalizationManager localizationService;

    public JsonStringLocalizerFactory(IJsonLocalizationManager localizationService)
    {
        this.localizationService = localizationService;
    }

    public IStringLocalizer Create(Type resourceSource)
    {
        return new JsonStringLocalizer(localizationService);
    }

    public IStringLocalizer Create(string baseName, string location)
    {
        return new JsonStringLocalizer(localizationService);
    }
}
