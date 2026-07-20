using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.IdentityAccount.Application.AdminManagement.DTOs;

public class UserCreateEditDto
{
    [HelpdeskRequired]
    [HelpdeskStringLength(255, MinimumLength = 2)]
    public required string UserName { get; set; }

    public string? Password { get; set; }

    public string? Name { get; set; }
    public string? Surname { get; set; }

    [HelpdeskRequired]
    [HelpdeskEmailAddress]
    public required string Email { get; set; }

    [HelpdeskPhone]
    public string? Phone { get; set; }

    [HelpdeskRequired]
    public bool Active { get; set; }

    [HelpdeskRequired]
    public bool LockoutEnabled { get; set; }

    public Dictionary<string, bool>? UserRoles { get; set; }
}