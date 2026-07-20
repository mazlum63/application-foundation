namespace Helpdesk.IdentityAccount.Domain.RoleManagement.Permissions;

public static class RolePermissions
{
    public const string GroupName = "Role";

    public static class Permissions
    {
        public const string Create = GroupName + "Create";
        public const string Read = GroupName + "Read";
        public const string Edit = GroupName + "Edit";
        public const string Delete = GroupName + "Delete";
    }
}