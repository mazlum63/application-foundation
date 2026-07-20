namespace Helpdesk.IdentityAccount.Domain.UserManagement.Permissions;

public static class UserPermissions
{
    public const string GroupName = "User";

    public static class Permissions
    {
        public const string Create = GroupName + "Create";
        public const string Read = GroupName + "Read";
        public const string Edit = GroupName + "Edit";
        public const string Delete = GroupName + "Delete";
    }
}