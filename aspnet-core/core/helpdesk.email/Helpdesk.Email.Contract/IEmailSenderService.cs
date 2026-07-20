namespace Helpdesk.Email.Contract;

public interface IEmailSenderService
{
    Task SendEmailAsync(string subject, string body);
}
