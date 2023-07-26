using DigitalPIR.Server.DTOs;
using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace DigitalPIR.Server.Services.EmailService
{
    public class EmailService : IEmailService
    {

        private readonly EmailConfiguration _emailConfig;

        public EmailService(EmailConfiguration emailConfig)
        {
            _emailConfig = emailConfig;
        }

        public MimeMessage CreateEmailMessage(string email, string message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(MailboxAddress.Parse(_emailConfig.UserName));
            emailMessage.To.Add(MailboxAddress.Parse(email));
            emailMessage.Subject = $"{_emailConfig.UserName}";
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = message };
            return emailMessage;
        }
        public void Send(MimeMessage mailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    //Development
                    //client.Connect(_emailConfig.SmtpServer, _emailConfig.Port);
                    //client.Authenticate(_emailConfig.UserName, _emailConfig.Password);


                    //Production
                    client.Connect(_emailConfig.SmtpServer, _emailConfig.Port, SecureSocketOptions.None);


                    client.Send(mailMessage);

                }
                catch
                {
                    //log an error message or throw an exception or both.
                    throw;
                }
                finally
                {
                    client.Disconnect(true);
                    client.Dispose();
                }
            }
        }

    }
}
