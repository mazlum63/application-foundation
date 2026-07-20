using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter,
        AllowMultiple = false)]
public class HelpdeskEmailAddressAttribute : DataTypeAttribute
{
    public HelpdeskEmailAddressAttribute() : base(DataType.EmailAddress)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        if (value is string valueAsString && !valueAsString.AsSpan().ContainsAny('\r', '\n'))
        {
            int index = valueAsString.IndexOf('@');
            bool isValid = index > 0 &&
                 index != valueAsString.Length - 1 &&
                 index == valueAsString.LastIndexOf('@');

            if (isValid)
                return ValidationResult.Success;
        }

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.InvalidEmail, name];

        return new ValidationResult(error);
    }
}
