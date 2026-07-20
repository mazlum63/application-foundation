using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

public class ChangePasswordDto
{
    [HelpdeskRequired]
    [HelpdeskStringLength(255, MinimumLength = 6)]
    [HelpdeskRegularExpression(@"(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[-_.%#*]).{6,}$")]
    public required string CurrentPassword { get; set; }

    [HelpdeskRequired]
    public required PasswordGroup PasswordGroup { get; set; }
}