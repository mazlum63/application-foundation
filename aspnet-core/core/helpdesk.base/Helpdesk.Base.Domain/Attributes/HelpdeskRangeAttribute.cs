using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Helpdesk.Base.Domain.Attributes;

public class HelpdeskRangeAttribute : RangeAttribute
{
    public HelpdeskRangeAttribute(int minimum, int maximum) : base(minimum, maximum)
    {
    }
    public HelpdeskRangeAttribute(double minimum, double maximum) : base(minimum, maximum)
    {
    }

    public HelpdeskRangeAttribute([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type type,
        string minimum,
        string maximum) : base(type, minimum, maximum)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var isValid = base.IsValid(value);

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.BetweenRange, name, this.Minimum, this.Maximum];

        return new ValidationResult(error);
    }
}
