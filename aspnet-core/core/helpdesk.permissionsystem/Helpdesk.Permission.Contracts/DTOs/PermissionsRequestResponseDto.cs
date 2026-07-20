namespace Helpdesk.Permission.Contracts.DTOs;

public class PermissionsRequestResponseDto
{
    public required List<ResponsePermissionGroup> PermissionGroups { get; set; }
}
public class ResponsePermissionGroup
{
    public string? Name { get; set; }
    public required string DisplayName { get; set; }
    public required List<ResponsePermission> Permissions { get; set; }
}

public class ResponsePermission
{
    public required string Name { get; set; }
    public required string DisplayName { get; set; }
    public bool IsGranted { get; set; }
}