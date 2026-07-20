using Helpdesk.Email.Contract;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace Helpdesk.Email;

public class EmailSenderService : IEmailSenderService
{
    public async Task SendEmailAsync(string subject, string body)
    {
        MimeMessage email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(EmailInfo.Sender));
        email.To.Add(MailboxAddress.Parse(EmailInfo.Receiver));
        email.Subject = subject;
        email.Body = new TextPart(TextFormat.Html) { Text = body };

        using var smtp = new SmtpClient();
        smtp.Connect("smtp.ethereal.email", 587, SecureSocketOptions.StartTls);
        smtp.Authenticate(EmailInfo.Sender, EmailInfo.Password);
        string result = await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }

    private static class EmailInfo
    {
        private const string Domain = "@ethereal.email";
        public const string Sender = "gerhard47" + Domain;
        public const string Receiver = Sender;
        public const string Password = "fCXM3jB6dDPvWARq5A";
    }
}
