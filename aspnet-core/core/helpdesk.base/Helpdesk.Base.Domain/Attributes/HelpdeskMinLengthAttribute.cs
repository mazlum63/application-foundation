using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

public class HelpdeskMinLengthAttribute : MinLengthAttribute
{
    public HelpdeskMinLengthAttribute(int length) : base(length)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var isValid = base.IsValid(value);

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.MinLengthStringArray, name, this.Length];

        return new ValidationResult(error);
    }
}
