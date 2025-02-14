using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Services.DatabaseFactory;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Threading;
using System.Timers;
using static QRCoder.PayloadGenerator.SwissQrCode;

namespace DigitalPIR.Server.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly ContextFactory _factory;
        private readonly EmailConfiguration _emailConfiguration;
        private readonly AppSettings _appSettings;

        public NotificationService(ContextFactory ctx, EmailConfiguration configuration, IOptions<AppSettings> appSettings)
        {
            _factory = ctx;
            _emailConfiguration = configuration;
            _appSettings = appSettings.Value;
        }

        public void StartTimer()
        {
            var myTimer = new System.Timers.Timer(10 * 60 * 1000); //one hour in milliseconds 60 * 60 * 1000
            myTimer.Elapsed += new ElapsedEventHandler(EveryHour);
            myTimer.Start();
        }


        public async void EveryHour(object src, ElapsedEventArgs e)
        {
            int id = 0;

            Notification _noti = new Notification();
            string NotiMessage = "A PIR which is related to you is out of time with none movement, you can check more in the DigitalPIR system \n" +
                $"Please log in into: {_appSettings.DigitalPIRUrl}\r\n\r\nIf you don’t remember your user and/or password please contact: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";

            //var tkts = _context.PIR.Where(p => p.Date.Year == DateTime.Now.Year && p.IsActive == true).ToList();

            int i = 0;
            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            try
            {
                using var _context = _factory.CreateDbContext();
                var timeLimits = await _context.AlertTimeLimits.ToListAsync();
                while (true)
                {
                    try
                    {
                        var pirs = _context.PIR.Include(p => p.MadeBy).Include(p=>p.Staff).Include(p=>p.CompanyStaff).Include(p => p.Company).ThenInclude(c => c.Flags).Include(p => p.Supplier).ThenInclude(s => s.Contacts).ThenInclude(c => c.Contacts).Include(p => p.Supplier.Contacts.OutsideContacts)
                            .Where(p => p.Date.Year == DateTime.Now.Year && p.IsActive == true && p.Status != 6 && p.OutOfLimitNotified == false).Skip((i) * (int)100).Take((int)100).ToList();
                        foreach (var pir in pirs)
                        {
                            AlertTimeLimit times = new AlertTimeLimit();
                            int timingStatus = 0;
                            string message = string.Empty;

                            switch (pir.FollowUpStatus)
                            {
                                case 0: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 1); message = $" in the status \"Created\""; break;
                                case 1: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 2); message = $" in the status \"Revision(MC)\""; break;
                                case 2: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == pir.Company.Flags.AlertID); message = $" to create the {pir.Company.Flags.DocumentationName} Documentation"; break;
                                case 3:
                                    message = $" for the supplier {pir.Supplier.SupplierName} to respond";
                                    if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                                        times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 3);
                                    else
                                        times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 4);
                                    break;
                                case 4:
                                    message = $" waiting for parts to be sent";
                                    switch (pir.ScrapAt)
                                    {
                                        case 3: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 16); break;
                                        case 4: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 17); break;
                                        case 5: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 18); break;
                                        case 6: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 19); break;
                                        case 7: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 20); break;
                                        case 8: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 21); break;
                                        case 9: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 22); break;
                                    }
                                    break;
                                case 5:
                                    message = "waiting for confirmation that the pir is completed";
                                    times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 23); break;
                                case 7: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 2); message = "waiting for your analysis"; break;
                                case 8: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 1); message = "waiting for needed changes"; break;
                            }

                            if ((DateTime.Now - pir.LastMoveDate).TotalHours > times.Overdue)
                            {
                                switch (pir.FollowUpStatus)
                                {
                                    case 0:
                                    case 1:
                                    case 8:
                                        _noti = new Notification
                                        {
                                            MadeBy = "System",
                                            TargetRelation = pir.PIRID,
                                            NotificationType = "LimitDate",
                                            Message = $"The PIR {pir.ControlNumber} exceeded the deadline {message}",
                                            Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == pir.MadeBy.UserID),
                                            IsAccepted = false,
                                            EntryDate = DateTime.Now
                                        };
                                        break;
                                    case 2:
                                    case 3:
                                    case 4:
                                    case 5:
                                    case 7:
                                        _noti = new Notification
                                        {
                                            MadeBy = "System",
                                            TargetRelation = pir.PIRID,
                                            NotificationType = "LimitDate",
                                            Message = $"The PIR {pir.ControlNumber} exceeded the deadline {message}",
                                            Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == pir.Staff.UserID),
                                            IsAccepted = false,
                                            EntryDate = DateTime.Now
                                        };
                                        break;
                                }

                                try
                                {
                                    _context.Notifications.Add(_noti);
                                    await _context.SaveChangesAsync();

                                    pir.OutOfLimitNotified = true;

                                    _context.PIR.Entry(pir).State = EntityState.Modified;
                                    await _context.SaveChangesAsync();
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Failed: {ex.Message} \n {ex.StackTrace}");
                                }

                                if (await ValidateEmail(_noti.Staff.Email))
                                {
                                    try
                                    {


                                        emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                                        emailMessage.To.Add(MailboxAddress.Parse(_noti.Staff.Email));
                                        emailMessage.Subject = "DigitalPIR@no-reply.com";
                                        emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {_noti.Message} \n\n {NotiMessage}" };
                                        client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                                        client.Send(emailMessage);
                                        client.Disconnect(true);
                                        client.Dispose();

                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Connection failed: {ex.Message} \n {ex.StackTrace}");
                                    }
                                }

                                if (pir.FollowUpStatus == 3)
                                {
                                    if (pir.Supplier.Contacts != null)
                                    {
                                        if(pir.Supplier.Contacts.Contacts != null)
                                        {
                                            foreach (var contact in pir.Supplier.Contacts.Contacts)
                                            {
                                                var noti = new Notification
                                                {
                                                    MadeBy = "System",
                                                    TargetRelation = pir.PIRID,
                                                    NotificationType = "LimitDate",
                                                    Message = $"The PIR {pir.ControlNumber} exceeded the deadline {message}",
                                                    Staff = await _context.Users.Where(u => u.UserID == contact.UserID).FirstOrDefaultAsync(),
                                                    IsAccepted = false,
                                                    EntryDate = DateTime.Now
                                                };

                                                try
                                                {
                                                    _context.Notifications.Add(noti);
                                                    await _context.SaveChangesAsync();
                                                }
                                                catch (Exception ex)
                                                {
                                                    Console.WriteLine($"Failed: {ex.Message} \n {ex.StackTrace}");
                                                }

                                                if (await ValidateEmail(_noti.Staff.Email))
                                                {
                                                    try
                                                    {
                                                        emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                                                        emailMessage.To.Add(MailboxAddress.Parse(noti.Staff.Email));
                                                        emailMessage.Subject = "DigitalPIR@no-reply.com";
                                                        emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {_noti.Message} \n\n {NotiMessage}" };
                                                        client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                                                        client.Send(emailMessage);
                                                        client.Disconnect(true);
                                                        client.Dispose();

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        Console.WriteLine($"Connection failed: {ex.Message} \n {ex.StackTrace}");
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    if (pir.Supplier.Contacts.OutsideContacts != null)
                                    {
                                        foreach (var contact in pir.Supplier.Contacts.OutsideContacts)
                                        {
                                            if (await ValidateEmail(contact.Email))
                                            {
                                                try
                                                {
                                                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                                                    emailMessage.To.Add(MailboxAddress.Parse(contact.Email));
                                                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                                                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: System \n\n The PIR {pir.ControlNumber} exceeded the deadline waiting for the supplier response \n\n {NotiMessage}" };
                                                    client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                                                    client.Send(emailMessage);
                                                    client.Disconnect(true);
                                                    client.Dispose();

                                                }
                                                catch (Exception ex)
                                                {
                                                    Console.WriteLine($"Connection failed: {ex.Message} \n {ex.StackTrace}");
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (pirs == null || !pirs.Any())
                        {
                            break;
                        }

                        i++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Connection failed: {ex.Message} \n {ex.StackTrace}");
                        break;
                    }
                }
                _context.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Connection failed: {ex.Message} \n {ex.StackTrace}");
            }
        }
        protected async Task<bool> ValidateEmail(string? email)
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
    }

    public interface INotificationService
    {
        void StartTimer();
    }
}
