using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

public class ConfirmEmailChangeDto
{
    [HelpdeskRequired]
    public Guid UserId { get; set; }

    [HelpdeskRequired]
    public required string Email { get; set; }

    [HelpdeskRequired]
    public required string Code { get; set; }
}