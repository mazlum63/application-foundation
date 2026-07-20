using Microsoft.AspNetCore.Authorization;

namespace Helpdesk.Permission.Contracts;

public class PermissionRequirement(string permissionName) : IAuthorizationRequirement
{
    public string PermissionName { get; private set; } = permissionName;
}