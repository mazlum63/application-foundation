namespace Helpdesk.IdentityAccount.Domain.ProfileManagement;

public class ProfileInfoCodes
{
    private const string BaseText = "IdentityAccount__Profile:Info:UI:";
    public static class Profile
    {
        public const string ProfileUpdated = $"{BaseText}001001";
        public const string EmailUpdated = $"{BaseText}001002";
        public const string PasswordUpdated = $"{BaseText}001003";
        public const string AccountDeleted = $"{BaseText}001004";
        public const string ChangeEmailSent = $"{BaseText}001005";
    }
    public static class Authenticator
    {
        public const string AuthKeyCreate = $"{BaseText}001101";
        public const string AuthKeyReset = $"{BaseText}001102";
        public const string AuthKeyEnabled = $"{BaseText}001103";
        public const string AuthKeyDisabled = $"{BaseText}001104";
    }
}
