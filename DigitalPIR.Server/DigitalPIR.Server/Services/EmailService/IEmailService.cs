using DigitalPIR.Server.DTOs;
using MimeKit;

namespace DigitalPIR.Server.Services.EmailService
{
    public interface IEmailService
    {
        public MimeMessage CreateEmailMessage(string email, string message);

        public void Send(MimeMessage mailMessage);


        public Task<List<EmailSended>> SendEmailToSupplierGroup(int SupplierID, NotificacionWMessageDto notification);
    }
}
