using MailKit.Security;
using MimeKit;
using MailKit;

namespace ThienRPGNews.Services.Emails
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_config["SmtpSettings:SenderName"], _config["SmtpSettings:SenderEmail"]!));
            email.To.Add(new MailboxAddress("", toEmail));
            email.Subject = subject;
            email.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(_config["SmtpSettings:Server"]!, int.Parse(_config["SmtpSettings:Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_config["SmtpSettings:Username"]!, _config["SmtpSettings:Password"]!);

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
