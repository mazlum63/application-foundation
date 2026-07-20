using Helpdesk.Email.Contract;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Helpdesk.IdentityAccount.Application.EmailManagement
{
    public class EmailAppService : IEmailAppService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailSenderService emailSender;

        public EmailAppService(UserManager<ApplicationUser> userManager, IEmailSenderService emailSender)
        {
            this.userManager = userManager;
            this.emailSender = emailSender;
        }

        public async Task SendForgotPasswordEmailAsync(ApplicationUser input)
        {
            string token = await userManager.GeneratePasswordResetTokenAsync(input);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            string url = $"https:\\\\localhost:7287/Identity/Account/ResetPassword?code={token}&email={input.Email}";
            string body = @$"<p>Username: {input.UserName}</p>
                <p>Please click on the fallowing link to reset your password.</p>
                <a href=\""{url}\"">Click here</a>";

            await emailSender.SendEmailAsync("Reset Password", body);
        }

        public async Task SendEmailConfirmationTokenAsync(ApplicationUser user)
        {
            string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            string url = $"https:\\\\localhost:7287/Identity/Account/ConfirmEmail?userId={user.Id}&code={token}";
            string body = @$"<p>Hello: {user.UserName}</p>
                <p>Please confirm your email address by clicking on the fallowing link.</p>
                <a href=\""{url}\"">Click here</a>";

            await emailSender.SendEmailAsync("Email Confirmation", body);
        }

        public async Task SendEmailChangeTokenAsync(ApplicationUser user, string newEmail)
        {
            string token = await userManager.GenerateChangeEmailTokenAsync(user, newEmail);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            string url = $"http:\\\\localhost:4200/ConfirmEmailChange?userId={user.Id}&email={newEmail}&code={token}";
            string body = @$"<p>Hello: {user.UserName}</p>
                <p>Please confirm your email changing request by clicking on the fallowing link.</p>
                <a href=\""{url}\"">Click here</a>";

            await emailSender.SendEmailAsync("Email Confirmation", body);
        }
    }
}
