using Helpdesk.JsonLocalization.Contract;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace Helpdesk.JsonLocalization;

public class JsonStringLocalizer : IStringLocalizer
{
    private readonly IJsonLocalizationManager localizationService;

    public JsonStringLocalizer(IJsonLocalizationManager localizationService)
    {
        this.localizationService = localizationService;
    }

    public LocalizedString this[string name]
    {
        get
        {
            var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var value = localizationService.GetString(culture, name);
            var notFound = value == null || value == name;
            return new LocalizedString(name, value ?? name, notFound);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            return new(name, string.Format(this[name].Value, arguments), false);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var result = localizationService.GetStrings(culture);

        return GetStrings(result.Value);
    }

    private IEnumerable<LocalizedString> GetStrings(List<LocalizationInfo> localizationInfos)
    {
        var strings = new List<LocalizedString>();
        foreach (var item in localizationInfos)
        {
            var localizedStrings = item.Texts.Select(kv => new LocalizedString(kv.Key, kv.Value, false));
            strings.AddRange(localizedStrings);

        }
        return strings;
    }
}
