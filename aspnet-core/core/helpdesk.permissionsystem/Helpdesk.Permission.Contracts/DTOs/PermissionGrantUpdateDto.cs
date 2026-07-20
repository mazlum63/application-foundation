namespace Helpdesk.Permission.Contracts.DTOs;

public class PermissionGrantUpdateDto
{
    public required List<PermissionGransProperties> Permissions { get; set; }
}
public class PermissionGransProperties
{
    public required string Name { get; set; }
    public bool IsGranted { get; set; }
}