namespace Helpdesk.IdentityAccount.Domain.RoleManagement;

public class RoleErrorCodes
{
    private const string BaseText = "IdentityAccount__Roles:Error:UI:";
    public const string RoleAlreadyExists = $"{BaseText}006001";
    public const string RoleNotExists = $"{BaseText}006002";
    public const string RolesNotExists = $"{BaseText}006003";
}
