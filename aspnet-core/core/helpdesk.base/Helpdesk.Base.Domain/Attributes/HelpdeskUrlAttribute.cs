using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter,
        AllowMultiple = false)]
public class HelpdeskUrlAttribute : DataTypeAttribute
{
    public HelpdeskUrlAttribute()
            : base(DataType.Url)
    {
    }
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {

        if (value == null)
        {
            return ValidationResult.Success;
        }

        var isValid = value is string valueAsString &&
            (valueAsString.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || valueAsString.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || valueAsString.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase));

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.InvalidUrl, name];

        return new ValidationResult(error);
    }
}
