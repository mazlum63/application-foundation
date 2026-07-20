using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Helpdesk.JsonLocalization.Contract;

namespace Helpdesk.JsonLocalization;

public class JsonLocalizationManager : IJsonLocalizationManager
{
    public Result<List<LocalizationInfo>> GetStrings(string culture)
    {
        if (JsonLocalization.Localizations.TryGetValue(culture, out var value))
        {
            return ResultFactory.Success(value);
        }

        return ResultFactory.Success(new List<LocalizationInfo>());
    }

    public Result<List<LocalizationInfo>> GetUIStrings(string culture)
    {
        var result = GetStrings(culture);

        if (result.IsFailure || result.Value is null)
            return result;

        var resVal = result.Value.Select(v =>
        {
            return new LocalizationInfo()
            {
                Name = v.Name,
                Texts = v.Texts.Where(t => !t.Key.StartsWith("BEOnly")).ToDictionary(entry => entry.Key, entry => entry.Value)
            };
        }).ToList();

        return ResultFactory.Success(resVal);
    }

    public string GetString(string culture, string name)
    {
        if (string.IsNullOrWhiteSpace(culture) || string.IsNullOrWhiteSpace(name))
            return name;

        if (!name.Contains("__"))
            return name;

        var (resource, key) = SplithResourceAndKey(name);
        if (JsonLocalization.Localizations.TryGetValue(culture, out var value))
        {
            var resourceLocalizations = value.Find(v => v.Name == resource);

            if (resourceLocalizations is not null && resourceLocalizations.Texts.TryGetValue(key, out var message))
            {
                return message;
            }
        }
        return key;
    }

    private static (string, string) SplithResourceAndKey(string name)
    {
        var keyParts = name.Split("__");

        string resource = keyParts[0];
        string key = keyParts[1];

        return (resource, key);
    }
}
