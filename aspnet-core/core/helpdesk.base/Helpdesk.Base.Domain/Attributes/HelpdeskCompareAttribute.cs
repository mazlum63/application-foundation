using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

public class HelpdeskCompareAttribute : CompareAttribute
{
    public HelpdeskCompareAttribute(string otherProperty) : base(otherProperty)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var validationResult = base.IsValid(value, validationContext);

        if (validationResult == ValidationResult.Success)
        {
            return validationResult;
        }

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.ComparisonFailed, name, OtherProperty];

        return new ValidationResult(error);
    }
}
