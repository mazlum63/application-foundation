using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.IdentityAccount.Application.UserManagement.DTOs;

public class PasswordGroup
{
    [HelpdeskRequired]
    [HelpdeskStringLength(255, MinimumLength = 6)]
    [HelpdeskRegularExpression(@"(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[-_.%#*]).{6,}$")]
    public required string Password { get; set; }

    [HelpdeskRequired]
    [HelpdeskCompare("Password")]
    public required string ConfirmPassword { get; set; }
}