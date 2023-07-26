using MimeKit;

namespace DigitalPIR.Server.Services.EmailService
{
    public interface IEmailService
    {
        public MimeMessage CreateEmailMessage(string email, string message);

        public void Send(MimeMessage mailMessage);
    }
}
