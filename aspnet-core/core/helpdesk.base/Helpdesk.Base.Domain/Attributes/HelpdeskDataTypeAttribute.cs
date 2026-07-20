using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

public class HelpdeskDataTypeAttribute : DataTypeAttribute
{
    public HelpdeskDataTypeAttribute(DataType dataType) : base(dataType)
    {
    }
    public HelpdeskDataTypeAttribute(string customDataType) : base(customDataType)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var isValid = base.IsValid(value);

        if (isValid)
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.FieldInvalid, name];

        return new ValidationResult(error);
    }
}
