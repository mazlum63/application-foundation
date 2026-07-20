namespace Helpdesk.Base.Domain.Attributes;

public class GeneralValidationMessages
{
    private const string BaseText = "HelpdeskValidation__";
    public const string ComparisonFailed = $"{BaseText}ComparisonFailed";
    public const string InvalidValue = $"{BaseText}InvalidValue";
    public const string InvalidCreditCard = $"{BaseText}InvalidCreditCard";
    public const string InvalidEmail = $"{BaseText}InvalidEmail";
    public const string InvalidUrl = $"{BaseText}InvalidUrl";
    public const string InvalidPhoneNumber = $"{BaseText}InvalidPhoneNumber";
    public const string Required = $"{BaseText}Required";
    public const string InvalidFileExtension = $"{BaseText}InvalidFileExtension";
    public const string FieldInvalid = $"{BaseText}FieldInvalid";
    public const string MustBeNumber = $"{BaseText}MustBeNumber";
    public const string Length = $"{BaseText}Length";
    public const string MinLength = $"{BaseText}MinLength";
    public const string MaxLength = $"{BaseText}MaxLength";
    public const string MaxLengthStringArray = $"{BaseText}MaxLengthStringArray";
    public const string MinLengthStringArray = $"{BaseText}MinLengthStringArray";
    public const string MaxLengthString = $"{BaseText}MaxLengthString";
    public const string MinMaxLengthString = $"{BaseText}MinMaxLengthString";
    public const string BetweenRange = $"{BaseText}BetweenRange";
    public const string RegexMismatch = $"{BaseText}RegexMismatch";
    public const string SimpleNumberRequired = $"{BaseText}SimpleNumberRequired";
    public const string InvalidRawValue = $"{BaseText}InvalidRawValue";

    public const string ThisFieldInvalid = $"{BaseText}ThisFieldInvalid";
    public const string ThisFieldInvalidCreditCard = $"{BaseText}ThisFieldInvalidCreditCard";
    public const string ThisFieldInvalidEmail = $"{BaseText}ThisFieldInvalidEmail";
    public const string ThisFieldInvalidUrl = $"{BaseText}ThisFieldInvalidUrl";
    public const string ThisFieldInvalidPhone = $"{BaseText}ThisFieldInvalidPhone";
    public const string ThisFieldRequired = $"{BaseText}ThisFieldRequired";
    public const string ThisFieldMaxLength = $"{BaseText}ThisFieldMaxLength";
    public const string ThisFieldMinLength = $"{BaseText}ThisFieldMinLength";
    public const string ThisFieldMaxLengthString = $"{BaseText}ThisFieldMaxLengthString";
    public const string ThisFieldMinMaxLength = $"{BaseText}ThisFieldMinMaxLength";
    public const string ThisFieldRange = $"{BaseText}ThisFieldRange";
    public const string ThisFieldMin = $"{BaseText}ThisFieldMin";
    public const string ThisFieldMax = $"{BaseText}ThisFieldMax";
    public const string ThisFieldRegex = $"{BaseText}ThisFieldRegex";
    public const string ThisFieldFileExtensions = $"{BaseText}ThisFieldFileExtensions";
}