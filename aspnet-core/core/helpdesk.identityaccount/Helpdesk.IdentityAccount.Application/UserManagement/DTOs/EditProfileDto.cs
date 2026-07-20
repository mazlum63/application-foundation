namespace Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

public class EditProfileDto
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public required string Username { get; set; }
}