namespace ThienRPGNews.Services.Emails
{
    // [EMAIL]
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
