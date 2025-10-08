using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using System.Net.Mail;
using static QRCoder.PayloadGenerator.SwissQrCode;
using MailOther = MailKit.Net.Smtp;    




namespace DigitalPIR.Server.Services.EmailService
{
    public class EmailService : IEmailService
    {

        private readonly DatabaseContext context;
        private readonly EmailConfiguration _emailConfig;
        private readonly AppSettings _appSettings;
        private readonly EnvironmentConfiguration _env;

        public EmailService(EmailConfiguration emailConfig, DatabaseContext context, IOptions<AppSettings> appSettings, EnvironmentConfiguration env)
        {
            this._emailConfig = emailConfig;
            this.context = context;
            this._appSettings = appSettings.Value;
            this._env = env;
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
            using (var client = new MailOther.SmtpClient())
            {
                try
                {
                    //Development
                    //client.Connect(_emailConfig.SmtpServer, _emailConfig.Port);
                    //client.Authenticate(_emailConfig.UserName, _emailConfig.Password);


                    //Production
                    client.Connect(_emailConfig.SmtpServer, _emailConfig.Port, SecureSocketOptions.None);


                    //client.Send(mailMessage);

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

        public async Task<string> SendEmail(MailboxAddress contact, MimeMessage message)
        {
            try
            {

                string send = "";

                if (this._env.production)
                {
                    message.From.Add(MailboxAddress.Parse(_emailConfig.UserName));
                    message.To.Add(contact);
                    message.Subject = "DigitalPIR@no-reply.com";
                    using var client = new MailOther.SmtpClient();
                    await client.ConnectAsync(_emailConfig.SmtpServer, 25, SecureSocketOptions.None);
                    send = await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                    client.Dispose();
                }
                else
                {

                    message.From.Add(new MailboxAddress(this._emailConfig.From, this._emailConfig.UserName));
                    message.To.Add(contact);
                    message.Subject = "DigitalPIR@no-reply.com";
                    using var client = new MailOther.SmtpClient();

                    await client.ConnectAsync(this._emailConfig.SmtpServer, this._emailConfig.Port, this._env.production ? SecureSocketOptions.None : MailKit.Security.SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(this._emailConfig.UserName, this._emailConfig.Password);
                    send = await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                return send;
            }
            catch (SmtpException ex)
            {
                Console.WriteLine(ex);
                return @$"No email send, Env: {this._env.production}, SMTP Exception: ${ex.Message}";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return @$"No email send, Env: {this._env.production}, Other Exception: {ex.Message}";
            }

            //try
            //{

                //var fromAddress = new MailAddress("gerardomtzdev@gmail.com", "Gerardo Martínez");
                //var toAddress = new MailAddress(contact);
                //const string fromPassword = "pozqlotibropreaf";

                //var smtp = new SmtpClient
                //{
                //    Host = "smtp.gmail.com",
                //    Port = 587, // Usa 465 para SSL directo, 587 para STARTTLS
                //    EnableSsl = true,
                //    DeliveryMethod = SmtpDeliveryMethod.Network,
                //    UseDefaultCredentials = false,
                //    Credentials = new NetworkCredential("gerardomtzdev@gmail.com", "pozqlotibropreaf")
                //};

                //using (var messagem = new MailMessage(fromAddress, toAddress)
                //{
                //    Subject = "Test",
                //    Body = "Helllo my love",
                //    IsBodyHtml = false // Cambia a true si usas HTML
                //})
                //{
                //    await smtp.SendMailAsync(messagem);
                //}


                //var messagem = new MimeMessage();
                //message.From.Add(new MailboxAddress("Gerardo Martínez", "gerardomtzdev@gmail.com"));
                //message.To.Add(new MailboxAddress("Destinatario", contact));
                //message.Subject = "Prueba con MailKit";
                //message.Body = new TextPart("plain") { Text = "Mensaje de prueba." };

                //using var client = new MailOther.SmtpClient();
                //await client.ConnectAsync("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);
                //await client.AuthenticateAsync("gerardomtzdev@gmail.com", "pozqlotibropreaf");
                //await client.SendAsync(message);
                //await client.DisconnectAsync(true);

                //return true;
            //}
            //catch (SmtpException ex)
            //{
            //    Console.WriteLine(ex);
            //}
            //catch (Exception ex)
            //{
            //    //return StatusCode(StatusCodes.Status503ServiceUnavailable, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
            //    continue;
            //}

        }

        public async Task<List<EmailSended>> SendEmailToSupplierGroup(int SupplierID, NotificacionWMessageDto notification)
        {
            // Search Users
            Supplier supplier = await context.Suppliers.Include(p => p.Manager).Include(p => p.Director).Include(p => p.CostumeService).FirstOrDefaultAsync(p => p.SupplierID == SupplierID);
            List<string> contacts = new List<string>();

            var sends = new List<EmailSended>();

            if (supplier != null)
            {
                if(supplier.Manager != null)
                {
                    if (!string.IsNullOrEmpty(supplier.Manager.Email))
                    {
                        contacts.Add(supplier.Manager.Email);
                    }
                }

                if(supplier.Director != null)
                {
                    if (!string.IsNullOrEmpty(supplier.Director.Email))
                    {
                        contacts.Add(supplier.Director.Email);
                    }
                }

                if(supplier.CostumeService != null)
                {
                    if (!string.IsNullOrEmpty(supplier.CostumeService.Email))
                    {
                        contacts.Add(supplier.CostumeService.Email);
                    }
                }
            }

            // Get Window Persons
            var sup = await context.Suppliers
                .Include(p => p.AdditionalWPsToBeNotified)
                .FirstOrDefaultAsync(p => p.SupplierID == SupplierID);
            if (sup != null && sup.AdditionalWPsToBeNotified != null)
            {
                var windowpersons = sup.AdditionalWPsToBeNotified.ToList();
                if (windowpersons.Count() >= 1)
                {
                    foreach (var wp in windowpersons)
                    {
                        if (!string.IsNullOrEmpty(wp.Email))
                        {
                            contacts.Add(wp.Email);
                        }
                    }
                }
            }


            if (contacts.Count <= 0) return new List<EmailSended> { new EmailSended("No contacts found", "No email sending", DateTime.Now) };


            // Create Email Body
            var message = await this.CreateEmailBodyByNotificationType(notification);

            foreach (var contact in contacts) 
            {
                // Verify Email
                if (this.ValidateEmail(contact))
                {
                    try
                    {
                        var email = new MailboxAddress("Destinatario", contact);
                        var result = await this.SendEmail(email, message);
                        sends.Add(new EmailSended(contact, result, DateTime.Now));
                    }
                    catch (SmtpException ex)
                    {
                        Console.WriteLine(ex);
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
                else
                {                    
                    continue;
                }
            }

            return sends;
        }

        private bool ValidateEmail(string? email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        private string getPrivacyNotice()
        {
            return $"\nPlease log in into: {_appSettings.DigitalPIRUrl}\r\nIf you are external from COMPAS, log in into: https://ec2amaz-s74pd8m.compas-mexico.com:10300/DigitalPIR\r\n\r\nIf you don’t remember your user and/or password please contact to: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";
        }

        private async Task<MimeMessage> CreateEmailBodyByNotificationType(NotificacionWMessageDto notification)
        {
            var _noti = new Notification
            {
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                NotificationType = notification.NotificationType,
                Message = notification.Message,
                Staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == notification.StaffId),
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate
            };

            var message = new MimeMessage();

            string notiMessage = "";
            string target = "(Control Number Not Found)";

            switch (_noti.NotificationType)
            {
                case "NotGood": notiMessage = "A new not good part was reported to you, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "PIR":
                    PIR pirRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (pirRelation != null && !pirRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({pirRelation.ControlNumber})";
                    }
                    notiMessage = $"A new PIR {target}, was created and related to you, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "RevisionError":
                    PIR RevisionErrorrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RevisionErrorrelation != null && !RevisionErrorrelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({RevisionErrorrelation.ControlNumber})";
                    }
                    notiMessage = $"While on revision an error was found in a PIR {target} which is related to you: {_noti.Message}, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "RejectedPIR":
                    PIR RejectedPIRrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RejectedPIRrelation != null && !RejectedPIRrelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({RejectedPIRrelation.ControlNumber})";
                    }
                    notiMessage = $"A PIR {target} related to you was rejected: {_noti.Message}, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "LimitDate":
                    PIR LimitDaterelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (LimitDaterelation != null && !LimitDaterelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({LimitDaterelation.ControlNumber})";
                    }
                    notiMessage = $"A PIR {target} which is related to you is out of time with none movement, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "ForRevision":
                    PIR ForRevisionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionRelation != null && !ForRevisionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({ForRevisionRelation.ControlNumber})";
                    }
                    notiMessage = $"You were selected to make the revision of a PIR {target}, you can check this in the DigitalPIR system" + getPrivacyNotice(); break;

                case "ForRevisionMC":
                    PIR ForRevisionMCRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionMCRelation != null && !ForRevisionMCRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({ForRevisionMCRelation.ControlNumber})";
                    }
                    notiMessage = $"You have a new PIR {target} to make a revision, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "MotherCOmpanyAware":
                    PIR relation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    notiMessage = $"The Mother Company Staff is aware about the PIR {relation.ControlNumber}" + getPrivacyNotice();
                    break;

                case "TicketAccepted":
                    NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    notiMessage = $"The NG Ticket related to the part {ticket.Part} (by {ticket.MadeBy.DisplayName}) was ACCEPTED by the staff {_noti.MadeBy} on DigitalPIR system" + getPrivacyNotice();
                    break;

                case "TicketRejection":
                    NGTicket ticketRej = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    notiMessage = $"The NG Ticket related to the part {ticketRej.Part} (by {ticketRej.MadeBy.DisplayName}) was REJECTED by the staff {_noti.MadeBy} on DigitalPIR system" + getPrivacyNotice();
                    break;
                case "SortReportCreated":
                    SortReport report = await context.SortReports.FirstOrDefaultAsync(t => t.ReporttID == _noti.TargetRelation);
                    notiMessage = $"There is a new Sorting Report creted with the control number {report.ControlNumber} (by {notification.MadeBy}) and it was related to you on DigitalPIR system" + getPrivacyNotice();
                    break;

                case "CDCPDoc":
                    PIR CDCPDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRelation != null && !CDCPDocRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({CDCPDocRelation.ControlNumber})";
                    }
                    notiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;
                case "CDCPDocRevition":
                    PIR CDCPDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRevitionRelation != null && !CDCPDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({CDCPDocRevitionRelation.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} CDCP documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;
                case "PartsSent":
                    PIR PartSentRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PartSentRelation != null && !PartSentRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PartSentRelation.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} related parts have been shipped, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;
                case "StaffChanged":
                    PIR StaffChangedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (StaffChangedRelation != null && !StaffChangedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({StaffChangedRelation.ControlNumber})";
                    }
                    notiMessage = $"You were assigned to supply as the new Staff in the PIR {target}, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;

                case "PIRInformation":
                    PIR PIRInformationRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRInformationRelation != null && !PIRInformationRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRInformationRelation.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} has finished the Supplier Revision Succesfully, you can check more in the DigitalPIR system" + getPrivacyNotice(); break;

                case "Possible PIR Reject":
                    PIR PossiblePIRRejectRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PossiblePIRRejectRelation != null && !PossiblePIRRejectRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PossiblePIRRejectRelation.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} was rejected by the Staff {_noti.MadeBy}, Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + getPrivacyNotice(); break;

                case "PIR Rejection Denied":
                    PIR PIRRejectionDeniedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionDeniedRelation != null && !PIRRejectionDeniedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRRejectionDeniedRelation.ControlNumber})";
                    }
                    notiMessage = $"The General {_noti.Message} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is not valid. You must continue with the PIR flow. Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + getPrivacyNotice(); break;

                case "PIR Rejection Confirmed":
                    PIR PIRRejectionConfirmedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionConfirmedRelation != null && !PIRRejectionConfirmedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRRejectionConfirmedRelation.ControlNumber})";
                    }
                    notiMessage = $"The General {_noti.MadeBy} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is valid. The PIR was canceled & no more actions are needed for it. You can check the details in the DigitalPIR system" + getPrivacyNotice(); break;

                case "PIRCompleted":
                    PIR completedRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedRealtion != null && !completedRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedRealtion.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} has been marked as completed, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;
                case "Scrap Process":
                    PIR completedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedScrapRealtion != null && !completedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedScrapRealtion.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} has completed the Scrap process successfully, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;
                case "Scrap Process Started":
                    PIR startedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (startedScrapRealtion != null && !startedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({startedScrapRealtion.ControlNumber})";
                    }
                    notiMessage = $"The PIR {target} has begun the Scrap process, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;
                case "PIRClosed":
                    notiMessage = $"{_noti.Message}, you can check details in the DigitalPIR system" + getPrivacyNotice(); break;

                default: notiMessage = $"You have a new notification in DigitalPIR system from the user {_noti.MadeBy}" + getPrivacyNotice(); break;

            }


            message.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {notiMessage}" };
            return message;
        }

    }
}


public class EmailSended
{
    public string email { get; set; }
    public string send { get; set; }
    public DateTime date { get; set; }

    public EmailSended(string email, string send, DateTime date)
    {
        this.email = email;
        this.send = send;
        this.date = date;
    }
}