namespace Helpdesk.Permission.Contracts.Entities;

public class PermissionEntity : PermissionBaseEntity
{
    public required string GroupName { get; set; }
    public required string DisplayName { get; set; }
    public bool IsEnabled { get; set; } = true;
}