using Helpdesk.Base.Domain.ExceptionHandling;

namespace Helpdesk.JsonLocalization.Contract;

public interface IJsonLocalizationManager
{
    Result<List<LocalizationInfo>> GetStrings(string culture);
    Result<List<LocalizationInfo>> GetUIStrings(string culture);
    string GetString(string culture, string key);
}
