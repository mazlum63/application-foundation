using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter,
    AllowMultiple = false)]
public sealed class HelpdeskFileExtensionsAttribute : DataTypeAttribute
{
    public string Extensions { get; set; } = "png,jpg,jpeg,gif";

    public HelpdeskFileExtensionsAttribute() : base(DataType.Upload)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var isValid = CheckIsValid(value);

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.InvalidFileExtension, name, Extensions];

        return new ValidationResult(error);
    }

    private bool CheckIsValid(object? value)
    {
        if (value == null)
            return true;

        if (value is string valueAsString)
        {
            var extensionsNormalized = Extensions.Replace(" ", string.Empty).Replace(".", string.Empty).ToLowerInvariant();
            var extensionParsed = extensionsNormalized.Split(',').Select(e => "." + e);

            return extensionParsed.Contains(Path.GetExtension(valueAsString).ToLowerInvariant());
        }

        return false;
    }
}