namespace Helpdesk.IdentityAccount.Domain.ProfileManagement;

public class ProfileErrorCodes
{
    private const string BaseText = "IdentityAccount__Profile:Error:UI:";
    public static class Profile
    {
        public const string InvalidCurrentPassword = $"{BaseText}001001";
    }
}
