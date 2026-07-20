using Helpdesk.JsonLocalization.Contract;
using System.Reflection;
using System.Text.Json;

namespace Helpdesk.JsonLocalization;

public static class JsonLocalization
{
    internal static Dictionary<string, List<LocalizationInfo>> Localizations { get; private set; } = new();

    public static void LoadResources()
    {
        var types = GetTypes();
        foreach (var type in types)
        {
            var resourceNames = type.Assembly.GetManifestResourceNames();

            foreach (var resourceName in resourceNames)
            {

                var resourceStream = type.Assembly.GetManifestResourceStream(resourceName);
                if (resourceStream is null)
                    continue;

                using var reader = new StreamReader(resourceStream);
                var jsonDocument = JsonDocument.Parse(reader.ReadToEnd());
                if (jsonDocument is null)
                    continue;

                var module = GetModule(type.Name);
                AddJsonTexts(jsonDocument, resourceName, module);
            }
        }
    }

    private static IEnumerable<Type> GetTypes()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name!.StartsWith("Helpdesk"));

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes().Where(t => t.IsClass && t.GetCustomAttribute<LocalizationResourceAttribute>() is not null);
            foreach (var type in types)
            {
                yield return type;
            }
        }
    }

    private static void AddJsonTexts(JsonDocument jsonDocument, string resourceName, string moduleName)
    {
        var culture = GetCulture(resourceName);

        if (!Localizations.TryGetValue(culture, out var modules))
        {
            modules = [];
            Localizations[culture] = modules;
        }

        var module = modules.FirstOrDefault(m => m.Name == moduleName);
        if (module == null)
        {
            module = new LocalizationInfo
            {
                Name = moduleName,
                Texts = new Dictionary<string, string>()
            };
            modules.Add(module);
        }

        foreach (JsonProperty property in jsonDocument.RootElement.EnumerateObject())
        {
            module.Texts[property.Name] = property.Value.GetString() ?? string.Empty;
        }
    }

    private static string GetModule(string typeName)
    {
        return typeName.Replace("Resource", "");
    }

    private static string GetCulture(string resourceName)
    {
        var fileName = Path.GetFileNameWithoutExtension(resourceName);
        var nameParts = fileName.Split('.');
        var culture = nameParts[^1];

        return culture;
    }
}