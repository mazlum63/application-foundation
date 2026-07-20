namespace Helpdesk.IdentityAccount.Domain.RoleManagement;

public class UserErrorCodes
{
    private const string BaseText = "IdentityAccount__Users:Error:UI:";
    public const string UserAlreadyExists = $"{BaseText}007001";
    public const string UserNotExists = $"{BaseText}007002";
    public const string EmailAlreadyExists = $"{BaseText}007003";
}
