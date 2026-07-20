namespace Helpdesk.Permission.Contracts;

public interface IPermissionChecker
{
    Task<bool> HasUserPermissionAsync(Guid providerId, string permissionName);
}
