using MailKit;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace SME_Portal.Services
{
    public class SmtpEmailSender : SME_Portal.Interfaces.IEmailSender
    {
        private readonly IConfiguration _config;
        public SmtpEmailSender(IConfiguration config) => _config = config;

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var msg = new MimeKit.MimeMessage();
            msg.From.Add(new MimeKit.MailboxAddress("SME Portal", _config["Smtp:From"]));
            msg.To.Add(MimeKit.MailboxAddress.Parse(to));
            msg.Subject = subject;
            msg.Body = new MimeKit.BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(_config["Smtp:Host"], int.Parse(_config["Smtp:Port"]!),
                MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_config["Smtp:User"], _config["Smtp:Password"]);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
    }
}
