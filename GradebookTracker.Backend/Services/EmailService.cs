using System.Net;
using System.Net.Mail;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace GradebookTracker.Backend.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, string fromEmail = null);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body, string fromEmail = null)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");
            
            var host = smtpSettings["Host"] ?? "smtp.rishabhsoft.com";
            var port = int.Parse(smtpSettings["Port"] ?? "587");
            var username = smtpSettings["Username"]; 
            var password = smtpSettings["Password"];
            var systemFromEmail = smtpSettings["FromEmail"] ?? "no-reply@rishabhsoft.com";
            var senderEmail = fromEmail ?? systemFromEmail;

            string logEntry = $"[{DateTime.Now}] TO: {to} | SUBJECT: {subject} | BODY: {body}\n";
            File.AppendAllText("sent_emails_log.txt", logEntry);

            using (var client = new SmtpClient(host, port))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(username, password);
                client.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, "Gradebook Tracker"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(to);

                try 
                {
                    await client.SendMailAsync(mailMessage);
                    File.AppendAllText("sent_emails_log.txt", "SUCCESS: Email delivered to SMTP server.\n\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                    File.AppendAllText("sent_emails_log.txt", $"ERROR: SMTP Failure - {ex.Message}\n\n");
                }
            }
        }
    }
}
