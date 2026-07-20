using Helpdesk.IdentityAccount.Domain;

namespace Helpdesk.IdentityAccount.Application.EmailManagement;

public interface IEmailAppService
{
    Task SendForgotPasswordEmailAsync(ApplicationUser input);
    Task SendEmailConfirmationTokenAsync(ApplicationUser user);
    Task SendEmailChangeTokenAsync(ApplicationUser user, string newEmail);
}