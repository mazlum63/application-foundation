using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class HelpdeskCreditCardAttribute : DataTypeAttribute
{
    public HelpdeskCreditCardAttribute() : base(DataType.CreditCard)
    {
    }
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (CheckIsValid(value))
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.InvalidCreditCard, name];

        return new ValidationResult(error);
    }

    private static bool CheckIsValid(object? value)
    {
        if (value == null)
        {
            return true;
        }

        if (value is not string ccValue)
        {
            return false;
        }

        int checksum = 0;
        bool evenDigit = false;

        for (int i = ccValue.Length - 1; i >= 0; i--)
        {
            char digit = ccValue[i];
            if (!char.IsAsciiDigit(digit))
            {
                if (digit is '-' or ' ')
                {
                    continue;
                }

                return false;
            }

            int digitValue = (digit - '0') * (evenDigit ? 2 : 1);
            evenDigit = !evenDigit;

            while (digitValue > 0)
            {
                checksum += digitValue % 10;
                digitValue /= 10;
            }
        }

        return checksum % 10 == 0;
    }
}
