namespace Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

public class ApplicationUserDto
{
    public Guid Id { get; set; }
    public required string UserName { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public required string Email { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public string? ConcurrencyStamp { get; set; }
    public int AccessFailedCount { get; set; }
    public IList<string>? Roles { get; set; } = [];
}