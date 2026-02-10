namespace ApiAngularProject.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(global::System.String toEmail, global::System.String subject, global::System.String body);
    }

    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("your-app@example.com")); // המייל של האתר
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            // כאן משתמשים בפרטי שרת (למשל של Gmail או שרת בדיקות כמו Mailtrap)
            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("YOUR_EMAIL@gmail.com", "YOUR_APP_PASSWORD");
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
