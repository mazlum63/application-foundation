using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

public class HelpdeskRequiredAttribute : RequiredAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var isValid = base.IsValid(value);

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.Required, name];

        return new ValidationResult(error);
    }
}
