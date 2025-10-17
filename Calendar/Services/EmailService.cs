using Calendar.Helpers;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Calendar.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendMeetingConfirmationAsync(string ownerEmail, MeetingModel meeting)
        {
            using var client = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.EmailAddress, _emailSettings.EmailPassword),
                EnableSsl = true,
                UseDefaultCredentials = false
            };

            var mail = new MailMessage("from@example.com", ownerEmail)
            {
                Subject = $"Potvrzení schůzky {meeting.StartTime:dd.MM.yyyy HH:mm}",
                Body = $"""
                Dobrý den,

                {meeting.GuestName} si s vámi sjednal schůzku:
                Datum: {meeting.StartTime:dd.MM.yyyy}
                Čas: {meeting.StartTime:HH:mm} - {meeting.EndTime:HH:mm}
                """,
                IsBodyHtml = false
            };

            try
            {
                await client.SendMailAsync(mail);
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"SMTP Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner: {ex.InnerException.Message}");
                }
                throw;
            }
        }
    }
}
