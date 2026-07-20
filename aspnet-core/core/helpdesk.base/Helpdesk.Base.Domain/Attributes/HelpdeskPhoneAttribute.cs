using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter,
        AllowMultiple = false)]
public sealed class HelpdeskPhoneAttribute : DataTypeAttribute
{
    private const string AdditionalPhoneNumberCharacters = "-.()";
    private const string ExtensionAbbreviationExtDot = "ext.";
    private const string ExtensionAbbreviationExt = "ext";
    private const string ExtensionAbbreviationX = "x";

    public HelpdeskPhoneAttribute() : base(DataType.PhoneNumber)
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (CheckIsValid(value))
            return ValidationResult.Success;

        var localizer = validationContext.GetService<IStringLocalizer>()!;
        var name = validationContext.DisplayName;

        string error = ErrorMessage != null ? localizer[ErrorMessage] : localizer[GeneralValidationMessages.InvalidPhoneNumber, name];

        return new ValidationResult(error);
    }

    private static bool CheckIsValid(object? value)
    {
        if (value == null)
        {
            return true;
        }

        if (!(value is string valueAsString))
        {
            return false;
        }

        ReadOnlySpan<char> valueSpan = valueAsString.Replace("+", string.Empty).AsSpan().TrimEnd();
        valueSpan = RemoveExtension(valueSpan);

        bool digitFound = false;
        foreach (char c in valueSpan)
        {
            if (char.IsDigit(c))
            {
                digitFound = true;
                break;
            }
        }

        if (!digitFound)
        {
            return false;
        }

        foreach (char c in valueSpan)
        {
            if (!(char.IsDigit(c)
                || char.IsWhiteSpace(c)
                || AdditionalPhoneNumberCharacters.Contains(c)))
            {
                return false;
            }
        }

        return true;
    }

    private static ReadOnlySpan<char> RemoveExtension(ReadOnlySpan<char> potentialPhoneNumber)
    {
        int lastIndexOfExtension = potentialPhoneNumber
            .LastIndexOf(ExtensionAbbreviationExtDot, StringComparison.OrdinalIgnoreCase);
        if (lastIndexOfExtension >= 0)
        {
            ReadOnlySpan<char> extension = potentialPhoneNumber.Slice(
                lastIndexOfExtension + ExtensionAbbreviationExtDot.Length);
            if (MatchesExtension(extension))
            {
                return potentialPhoneNumber.Slice(0, lastIndexOfExtension);
            }
        }

        lastIndexOfExtension = potentialPhoneNumber
            .LastIndexOf(ExtensionAbbreviationExt, StringComparison.OrdinalIgnoreCase);
        if (lastIndexOfExtension >= 0)
        {
            ReadOnlySpan<char> extension = potentialPhoneNumber.Slice(
                lastIndexOfExtension + ExtensionAbbreviationExt.Length);
            if (MatchesExtension(extension))
            {
                return potentialPhoneNumber.Slice(0, lastIndexOfExtension);
            }
        }

        lastIndexOfExtension = potentialPhoneNumber
            .LastIndexOf(ExtensionAbbreviationX, StringComparison.OrdinalIgnoreCase);
        if (lastIndexOfExtension >= 0)
        {
            ReadOnlySpan<char> extension = potentialPhoneNumber.Slice(
                lastIndexOfExtension + ExtensionAbbreviationX.Length);
            if (MatchesExtension(extension))
            {
                return potentialPhoneNumber.Slice(0, lastIndexOfExtension);
            }
        }

        return potentialPhoneNumber;
    }

    private static bool MatchesExtension(ReadOnlySpan<char> potentialExtension)
    {
        potentialExtension = potentialExtension.TrimStart();
        if (potentialExtension.Length == 0)
        {
            return false;
        }

        foreach (char c in potentialExtension)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }

        return true;
    }
}
