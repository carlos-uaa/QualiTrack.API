using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Cors;
using DocumentFormat.OpenXml.InkML;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Configurations;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using DigitalPIR.Server.Services.EmailService;
using DigitalPIR.Server.DTOs.Notifications;
using System.Diagnostics;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;
        private readonly EmailConfiguration _emailConfiguration;
        private readonly AppSettings _appSettings;
        private readonly IEmailService emailService;

        public NotificationsController(DatabaseContext context, IMapper mapper, EmailConfiguration emailConfiguration, IOptions<AppSettings> appSettings, IEmailService _emailService)
        {
            this.context = context;
            this.mapper = mapper;
            this._emailConfiguration = emailConfiguration;
            _appSettings = appSettings.Value;
            this.emailService = _emailService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Notification>>> Get()
        {
            return await context.Notifications.Include(u => u.Staff).OrderByDescending(u => u.NotificationID).ToListAsync();
        }

        [HttpGet("{userID}", Name = "getNotification")]
        public async Task<ActionResult<List<Notification>>> Get(int userID, int page)
        {
           return await context.Notifications.Where(x => x.Staff.UserID == userID).Where(p => p.IsAccepted == false).Include(p=>p.Staff).OrderByDescending(u => u.NotificationID)
                .Skip(page * 10).Take(10).ToListAsync();
        }

        [HttpGet("total/{userID}")]
        public async Task<ActionResult<int>> GetTotal(int userID)
        {
            return await context.Notifications.Where(p=>p.IsAccepted == false).Where(x => x.Staff.UserID == userID).CountAsync();
        }

        [HttpGet("LimitsPIR")]
        public async Task<ActionResult> CheckLimitDates()
        {
            Models.Users staff = new Models.Users();
            int notified = 0;
            Notification _noti = new Notification();

            AlertTimeLimit times = new AlertTimeLimit();

            int statusCode = 210;
            string resultMessage = "No actions";

            string NotiMessage = "A PIR which is related to you is out of time with none movement, you can check more in the DigitalPIR system \n" +
                $"Please log in into: {_appSettings.DigitalPIRUrl}\r\n\r\nIf you don’t remember your user and/or password please contact: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";

            string FollowStatus = "";

            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            try
            {
                var pirs = await context.PIR.Include(p => p.MadeBy).Include(p=>p.Company).ThenInclude(c=>c.Flags).Include(p=>p.Supplier).Where(p => p.OutOfLimitNotified == false && p.Status != 3 && p.IsActive == true).ToListAsync();
                var AlertTimeLimits = await context.AlertTimeLimits.AsNoTracking().ToListAsync();

                if(pirs.Count == 0) 
                {
                    return StatusCode(210, new { notified = notified, message = resultMessage });
                }

                foreach (var pir in pirs)
                {
                    if (pir.FollowUpStatus == 11 || pir.FollowUpStatus == 6)
                    {
                        pir.OutOfLimitNotified = true;
                        continue;
                    }

                    switch (pir.FollowUpStatus)
                    {
                        case 0: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 1); break;
                        case 1: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 2); break;
                        case 2: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                        case 3:
                            if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                                times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 3);
                            else
                                times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 4);
                            break;
                        case 4:
                            switch (pir.ScrapAt)
                            {
                                case 3: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 16); break;
                                case 4: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 17); break;
                                case 5: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 18); break;
                                case 6: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 19); break;
                                case 7: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 20); break;
                                case 8: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 21); break;
                                case 9: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 22); break;
                            }
                            break;
                        case 5:
                            times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 23); break;
                        case 7: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 2); break;
                        case 8: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 1); break;
                        case 10: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 8); break;
                        case 12: times = AlertTimeLimits.FirstOrDefault(a => a.AlertTimeID == 16); break;
                    }

                    if ((DateTime.Now - pir.LastMoveDate).TotalHours >= times.Overdue)
                    {
                        if (statusCode == 204) statusCode = 200;

                        if (pir.FollowUpStatus == 4)
                        {
                            _noti = new Notification
                            {
                                MadeBy = "System",
                                TargetRelation = pir.PIRID,
                                NotificationType = "LimitDate",
                                Message = $"The PIR {pir.ControlNumber} exceeded the deadline to return the material",
                                Staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == pir.MadeBy.UserID),
                                IsAccepted = false,
                                EntryDate = DateTime.Now
                            };

                            if (await ValidateEmail(_noti.Staff.Email))
                            {
                                try
                                {

                                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                                    emailMessage.To.Add(MailboxAddress.Parse(staff.Email));
                                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n{_noti.Message} \n\n{NotiMessage}" };
                                    client.Connect(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                                    client.Send(emailMessage);
                                    client.Disconnect(true);
                                    client.Dispose();

                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex);
                                    statusCode = 206; resultMessage = $"Connection failed: {ex.Message} \n {ex.StackTrace}";
                                }
                            }
                        }
                        else
                        {
                            switch (pir.FollowUpStatus)
                            {
                                case 0: FollowStatus = "Created"; break;
                                case 1: FollowStatus = "Revision (MC)"; break;
                                case 2: FollowStatus = $"Creation of {pir.Company.Flags.DocumentationName} Documentation"; break;
                                case 3: FollowStatus = $"Sent to {pir.Supplier.SupplierName}"; break;
                                case 4: FollowStatus = "Ready to send Parts"; break;
                                case 5: FollowStatus = "Sent parts"; break;
                                case 6: FollowStatus = "Completed"; break;
                                case 7: FollowStatus = "Sent to Revision(COMPAS)"; break;
                                case 8: FollowStatus = "Returned"; break;
                                case 9: FollowStatus = "Rejected"; break;
                                case 10: FollowStatus = "Documentation Review"; break;
                                case 11: FollowStatus = "Closed"; break;
                                case 12: FollowStatus = "In Scrap Process"; break;
                                case 13: FollowStatus = "Scrap Process Completed"; break;
                            }

                            _noti = new Notification
                            {
                                MadeBy = "System",
                                TargetRelation = pir.PIRID,
                                NotificationType = "LimitDate",
                                Message = $"The PIR {pir.ControlNumber} exceeded the deadline in the status {FollowStatus}",
                                Staff = await context.Users.Include(u => u.Superiror).FirstOrDefaultAsync(u => u.UserID == pir.MadeBy.UserID),
                                IsAccepted = false,
                                EntryDate = DateTime.Now

                            };

                            if (await ValidateEmail(_noti.Staff.Email))
                            {
                                try
                                {

                                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                                    emailMessage.To.Add(MailboxAddress.Parse(_noti.Staff.Email));
                                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n{_noti.Message} \n\n{NotiMessage}" };
                                    client.Connect(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                                    client.Send(emailMessage);
                                    client.Disconnect(true);
                                    client.Dispose();

                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex);
                                    statusCode = 206; resultMessage = $"Connection failed: {ex.Message} \n {ex.StackTrace}";
                                }
                            }
                        }


                        context.Notifications.Add(_noti);
                        await context.SaveChangesAsync();

                        if (_noti.Staff.Superiror != null && _noti.Staff.Superiror.UserID > 0)
                        {
                            await NotifySuperior(_noti.Staff.Superiror.UserID, _noti);
                        }

                        pir.OutOfLimitNotified = true;

                        context.PIR.Entry(pir).State = EntityState.Modified;
                        await context.SaveChangesAsync();
                        notified++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                statusCode = 500; resultMessage = $"Connection failed: {ex.Message} \n {ex.StackTrace}";
            }
            
            return StatusCode(statusCode, new { notified= notified, message= resultMessage });
        }

        [HttpGet("GetExistRejectNotification/{pirID}", Name = "pirID")]
        public async Task<bool> GetExistRejectNotification(int pirID)
        {
            List<Notification> aviableNotifications = await context.Notifications.Where(n => n.IsAccepted == false && n.NotificationType == "Possible PIR Reject" && n.TargetRelation == pirID).ToListAsync();

            if(aviableNotifications != null && aviableNotifications.Count > 0)
                return true;

            return false;
        }

        [HttpPost]
        public async Task<ActionResult<Notification>> Post(NotificationsDTO notification)
        {
            Models.Users staff = new Models.Users();

            string NotiMessage = "";
            string messageForPlant = $"\nPlease log in into: {_appSettings.DigitalPIRUrl}\r\nIf you are external from COMPAS, log in into: https://ec2amaz-s74pd8m.compas-mexico.com:10300/DigitalPIR" +
                $"\r\n\r\nIf you don’t remember your user and/or password please contact to: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";

            var _noti = new Notification
            {
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                NotificationType = notification.NotificationType,
                Staff = await context.Users.Include(u=> u.Superiror).FirstOrDefaultAsync(u => u.UserID == notification.StaffId),
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate,
            };


            string target = "(Control Number not found)";

            switch (_noti.NotificationType)
            {
                case "NotGood": NotiMessage = "A new not good part was reported to you, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PIR": 
                    PIR pirRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (pirRelation != null)
                    {
                        target = $"({pirRelation.ControlNumber})";
                    }
                    NotiMessage = $"A new PIR {target}, was created and related to you, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "RevisionError":
                    PIR RevisionErrorrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RevisionErrorrelation != null)
                    {
                        target = $"({RevisionErrorrelation.ControlNumber})";
                    }
                    NotiMessage = $"While a revision an error was found in a PIR {target} which is related to you: {_noti.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "RejectedPIR":
                    PIR RejectedPIRrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RejectedPIRrelation != null)
                    {
                        target = $"({RejectedPIRrelation.ControlNumber})";
                    }
                    NotiMessage = $"A PIR {target} related to you was rejected: {_noti.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "LimitDate":
                    PIR LimitDaterelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (LimitDaterelation != null)
                    {
                        target = $"({LimitDaterelation.ControlNumber})";
                    }
                    NotiMessage = $"A PIR {target} which is related to you is out of time with none movement, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "ForRevision":
                    PIR ForRevisionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionRelation != null)
                    {
                        target = $"({ForRevisionRelation.ControlNumber})";
                    }
                    NotiMessage = $"You were selected to make the revision of a PIR {target}, you can check this in the DigitalPIR system" + messageForPlant; break;

                case "ForRevisionMC":
                    PIR ForRevisionMCRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionMCRelation != null)
                    {
                        target = $"({ForRevisionMCRelation.ControlNumber})";
                    }
                    NotiMessage = $"You have a new PIR {target} to make a revision, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "MotherCOmpanyAware":
                    PIR relation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    NotiMessage = $"The Mother Company Staff is aware about the PIR {relation.ControlNumber}" + messageForPlant; 
                    break;

                case "TicketAccepted":
                    NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticket.Part} (by {ticket.MadeBy.DisplayName}) was ACCEPTED by the staff {_noti.MadeBy} on DigitalPIR system" + messageForPlant; 
                    break;
                
                case "TicketRejection":
                    NGTicket ticketRej = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticketRej.Part} (by {ticketRej.MadeBy.DisplayName}) was REJECTED by the staff {_noti.MadeBy} on DigitalPIR system" + messageForPlant;
                    break;
                case "SortReportCreated":
                    SortReport report = await context.SortReports.FirstOrDefaultAsync(t => t.ReporttID == _noti.TargetRelation);
                    NotiMessage = $"There is a new Sorting Report creted with the control number {report.ControlNumber} (by {notification.MadeBy}) and it was related to you on DigitalPIR system" + messageForPlant;
                    break;

                case "CDCPDoc":
                    PIR CDCPDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRelation != null)
                    {
                        target = $"({CDCPDocRelation.ControlNumber})";
                    }
                    NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "CDCPDocRevition":
                    PIR CDCPDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRevitionRelation != null && !CDCPDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({CDCPDocRevitionRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} CDCP documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PSDoc":
                    PIR PSDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PSDocRelation != null)
                    {
                        target = $"({PSDocRelation.ControlNumber})";
                    }
                    NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PSDocRevition":
                    PIR PSDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PSDocRevitionRelation != null && !PSDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PSDocRevitionRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} PS documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PartsSent":
                    PIR PartSentRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PartSentRelation != null && !PartSentRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PartSentRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} related parts have been shipped, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "StaffChanged":
                    PIR StaffChangedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (StaffChangedRelation != null)
                    {
                        target = $"({StaffChangedRelation.ControlNumber})";
                    }
                    NotiMessage = $"You were assigned to supply as the new Staff in the PIR {target}, you can check details in the DigitalPIR system" + messageForPlant; break;

                case "PIRInformation":
                    PIR PIRInformationRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRInformationRelation != null)
                    {
                        target = $"({PIRInformationRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} was finished the Supplier Revision Succesfully, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "Possible PIR Reject":
                    PIR PossiblePIRRejectRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PossiblePIRRejectRelation != null)
                    {
                        target = $"({PossiblePIRRejectRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} was rejected by the Staff {_noti.MadeBy}, Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                case "PIR Rejection Denied":
                    PIR PIRRejectionDeniedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionDeniedRelation != null)
                    {
                        target = $"({PIRRejectionDeniedRelation.ControlNumber})";
                    }
                    NotiMessage = $"The General {_noti.Message} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is not valid. You must continue with the PIR flow. Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                case "PIR Rejection Confirmed":
                    PIR PIRRejectionConfirmedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionConfirmedRelation != null)
                    {
                        target = $"({PIRRejectionConfirmedRelation.ControlNumber})";
                    }
                    NotiMessage = $"The General {_noti.MadeBy} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is valid. The PIR was canceled & no more actions are needed for it. You can check the details in the DigitalPIR system" + messageForPlant; break;
                case "PIRCompleted":
                    PIR completedRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedRealtion != null && !completedRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has been marked as completed, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "Scrap Process":
                    PIR completedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedScrapRealtion != null && !completedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedScrapRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has completed the Scrap process successfully, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "Scrap Process Started":
                    PIR startedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (startedScrapRealtion != null && !startedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({startedScrapRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has begun the Scrap process, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "PIRClosed":
                    PIR closedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (closedRelation != null && !closedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({closedRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has been closed, you can check details in the DigitalPIR system" + messageForPlant; break;
                default: NotiMessage = $"You have a new notification in DigitalPIR system from the user {_noti.MadeBy}" + messageForPlant; break;
            }

            _noti.Message = NotiMessage;

            context.Add(_noti);
            await context.SaveChangesAsync();

            if (_noti.Staff.Superiror != null && _noti.Staff.Superiror.UserID > 0)
            {
                await NotifySuperior(_noti.Staff.Superiror.UserID, _noti);
            }


            var client = new SmtpClient();
            if (await ValidateEmail(_noti.Staff.Email))
            {
                try
                {
                    var emailMessage = new MimeMessage();

                    if (this._appSettings.Enviroment.production)
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                    }
                    else
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, MailKit.Security.SecureSocketOptions.SslOnConnect);
                        await client.AuthenticateAsync(this._emailConfiguration.UserName, this._emailConfiguration.Password);
                    }


                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                    emailMessage.To.Add(MailboxAddress.Parse(_noti.Staff.Email));
                    emailMessage.Sender = MailboxAddress.Parse(_emailConfiguration.UserName);
                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {NotiMessage}" };


                    var response = await client.SendAsync(emailMessage);
                }
                catch (Exception ex)
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                        client.Dispose();
                    }
                    return StatusCode(503, $"Connection failed: {ex.Message} \n {ex.StackTrace} \n usuario: {_emailConfiguration.UserName},{_noti.Staff.Email}");
                }
                finally
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                        client.Dispose();
                    }
                }
            }
            else
            {
                return StatusCode(StatusCodes.Status418ImATeapot, "Not a valid email");
            }

            var ret = (Notification)new CreatedAtRouteResult("getNotification", new { notificationId = _noti.NotificationID }, _noti).Value; ;
            return Ok(ret);
        }

        [HttpPost("WithMessage")]
        public async Task<ActionResult> CreateWithMessage (NotificacionWMessageDto notification)
        {
            Models.Users staff = new Models.Users();

            string NotiMessage = "";

            staff = await context.Users.Include(u => u.Superiror).FirstOrDefaultAsync(u => u.UserID == notification.StaffId);

            if (staff == null)
                return NotFound();

            string messageForPlant = $"\nPlease log in into: {_appSettings.DigitalPIRUrl}\r\nIf you are external from COMPAS, log in into: https://ec2amaz-s74pd8m.compas-mexico.com:10300/DigitalPIR\r\n\r\nIf you don’t remember your user and/or password please contact to: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";
    
            var _noti = new Notification
            {
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                NotificationType = notification.NotificationType,
                Message =notification.Message,
                Staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == notification.StaffId),
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate
            };


            

            string target = "(Control Number Not Found)";

            switch (_noti.NotificationType)
            {
                case "NotGood": NotiMessage = "A new not good part was reported to you, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PIR":
                    PIR pirRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (pirRelation != null && !pirRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({pirRelation.ControlNumber})";
                    }
                    NotiMessage = $"A new PIR {target}, was created and related to you, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "RevisionError":
                    PIR RevisionErrorrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RevisionErrorrelation != null && !RevisionErrorrelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({RevisionErrorrelation.ControlNumber})";
                    }
                    NotiMessage = $"While on revision an error was found in a PIR {target} which is related to you: {_noti.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "RejectedPIR":
                    PIR RejectedPIRrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (RejectedPIRrelation != null && !RejectedPIRrelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({RejectedPIRrelation.ControlNumber})";
                    }
                    NotiMessage = $"A PIR {target} related to you was rejected: {_noti.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "LimitDate":
                    PIR LimitDaterelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (LimitDaterelation != null && !LimitDaterelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({LimitDaterelation.ControlNumber})";
                    }
                    NotiMessage = $"A PIR {target} which is related to you is out of time with none movement, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "ForRevision":
                    PIR ForRevisionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionRelation != null && !ForRevisionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({ForRevisionRelation.ControlNumber})";
                    }
                    NotiMessage = $"You were selected to make the revision of a PIR {target}, you can check this in the DigitalPIR system" + messageForPlant; break;

                case "ForRevisionMC":
                    PIR ForRevisionMCRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (ForRevisionMCRelation != null && !ForRevisionMCRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({ForRevisionMCRelation.ControlNumber})";
                    }
                    NotiMessage = $"You have a new PIR {target} to make a revision, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "MotherCOmpanyAware":
                    PIR relation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    NotiMessage = $"The Mother Company Staff is aware about the PIR {relation.ControlNumber}" + messageForPlant;
                    break;

                case "TicketAccepted":
                    NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticket.Part} (by {ticket.MadeBy.DisplayName}) was ACCEPTED by the staff {_noti.MadeBy} on DigitalPIR system" + messageForPlant;
                    break;

                case "TicketRejection":
                    NGTicket ticketRej = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticketRej.Part} (by {ticketRej.MadeBy.DisplayName}) was REJECTED by the staff {_noti.MadeBy} on DigitalPIR system" + messageForPlant;
                    break;
                case "SortReportCreated":
                    SortReport report = await context.SortReports.FirstOrDefaultAsync(t => t.ReporttID == _noti.TargetRelation);
                    NotiMessage = $"There is a new Sorting Report creted with the control number {report.ControlNumber} (by {notification.MadeBy}) and it was related to you on DigitalPIR system" + messageForPlant;
                    break;
                case "CDCPDoc":
                    PIR CDCPDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRelation != null && !CDCPDocRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({CDCPDocRelation.ControlNumber})";
                    }
                    NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "CDCPDocRevition":
                    PIR CDCPDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (CDCPDocRevitionRelation != null && !CDCPDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({CDCPDocRevitionRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} CDCP documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PSDoc":
                    PIR PSDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PSDocRelation != null && !PSDocRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PSDocRelation.ControlNumber})";
                    }
                    NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PSDocRevition":
                    PIR PSDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PSDocRevitionRelation != null && !PSDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PSDocRevitionRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} PS documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                case "PartsSent":
                    PIR PartSentRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PartSentRelation != null && !PartSentRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PartSentRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} related parts have been shipped, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "StaffChanged":
                    PIR StaffChangedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (StaffChangedRelation != null && !StaffChangedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({StaffChangedRelation.ControlNumber})";
                    }
                    NotiMessage = $"You were assigned to supply as the new Staff in the PIR {target}, you can check details in the DigitalPIR system" + messageForPlant; break;

                case "PIRInformation":
                    PIR PIRInformationRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRInformationRelation != null && !PIRInformationRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRInformationRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has finished the Supplier Revision Succesfully, you can check more in the DigitalPIR system" + messageForPlant; break;

                case "Possible PIR Reject":
                    PIR PossiblePIRRejectRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PossiblePIRRejectRelation != null && !PossiblePIRRejectRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PossiblePIRRejectRelation.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} was rejected by the Staff {_noti.MadeBy}, Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                case "PIR Rejection Denied":
                    PIR PIRRejectionDeniedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionDeniedRelation != null && !PIRRejectionDeniedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRRejectionDeniedRelation.ControlNumber})";
                    }
                    NotiMessage = $"The General {_noti.Message} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is not valid. You must continue with the PIR flow. Reason: {_noti.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                case "PIR Rejection Confirmed":
                    PIR PIRRejectionConfirmedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (PIRRejectionConfirmedRelation != null && !PIRRejectionConfirmedRelation.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({PIRRejectionConfirmedRelation.ControlNumber})";
                    }
                    NotiMessage = $"The General {_noti.MadeBy} reviewed your PIR Rejection in the PIR {target} and concluded that the rejection is valid. The PIR was canceled & no more actions are needed for it. You can check the details in the DigitalPIR system" + messageForPlant; break;

                case "PIRCompleted":
                    PIR completedRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedRealtion != null && !completedRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has been marked as completed, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "Scrap Process":
                    PIR completedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (completedScrapRealtion != null && !completedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({completedScrapRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has completed the Scrap process successfully, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "Scrap Process Started":
                    PIR startedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == _noti.TargetRelation);
                    if (startedScrapRealtion != null && !startedScrapRealtion.ControlNumber.IsNullOrEmpty())
                    {
                        target = $"({startedScrapRealtion.ControlNumber})";
                    }
                    NotiMessage = $"The PIR {target} has begun the Scrap process, you can check details in the DigitalPIR system" + messageForPlant; break;
                case "PIRClosed":
                    NotiMessage = $"{_noti.Message}, you can check details in the DigitalPIR system" + messageForPlant; break;

                default: NotiMessage = $"You have a new notification in DigitalPIR system from the user {_noti.MadeBy}" + messageForPlant; break;
            }

            context.Add(_noti);
            await context.SaveChangesAsync();

            if (_noti.Staff.Superiror != null && _noti.Staff.Superiror.UserID > 0)
            {
                await NotifySuperior(_noti.Staff.Superiror.UserID, _noti);
            }


            var client = new SmtpClient();
            if (await ValidateEmail(staff.Email))
            {
                try
                {

                    if (this._appSettings.Enviroment.production)
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                    }
                    else
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, MailKit.Security.SecureSocketOptions.SslOnConnect);
                        await client.AuthenticateAsync(this._emailConfiguration.UserName, this._emailConfiguration.Password);
                    }


                    var emailMessage = new MimeMessage();
                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                    emailMessage.To.Add(MailboxAddress.Parse(staff.Email));
                    emailMessage.Sender = MailboxAddress.Parse(_emailConfiguration.UserName);
                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {NotiMessage}" };


                    var response = await client.SendAsync(emailMessage);

                }
                catch (Exception ex)
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                        client.Dispose();
                    }
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
                }
                finally
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                        client.Dispose();
                    }
                }
            }
            else
            {
                return StatusCode(StatusCodes.Status418ImATeapot, "Not a valid email");
            }

            return Ok(_noti);
        }

        [HttpPost("Test")]
        public async Task<ActionResult> TestEmail(string user)
        {

            string NotiMessage = "";
            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            if (await ValidateEmail(user))
            {
                try
                {
                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                    emailMessage.To.Add(MailboxAddress.Parse(user));
                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"this is a test message to test emails" };
                    client.Connect(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                    client.Send(emailMessage);
                    client.Disconnect(true);
                    client.Dispose();

                }
                catch (Exception ex)
                {
                    throw new HostAbortedException(ex.Message);
                }
            }
            else
            {
                throw new BadHttpRequestException($"{user} not a valid email");
            }


            return Ok();
        }

        [HttpPost("EmailToSupplierGroup")]
        public async Task<ActionResult> CreateEmailToSupplierGroup([FromBody] EmailToSupplierGroupDto dto)
        {
            int SupplierID = dto.SupplierID;
            NotificacionWMessageDto notification = dto.Notification;

            var result = await this.emailService.SendEmailToSupplierGroup(SupplierID, notification);


            return Ok(result);
        }

        [HttpPost("Many")]
        public async Task<ActionResult> CreateMany(LoopNotif template)
        {
            var users = new List<Models.Users>();
            bool error = false;
            int notsent = 0;

            if (template.position != null)
            {
                users = await context.Users.Include(p => p.UserType).Include(u => u.Superiror).Include(p=>p.AlternativeUsersTypes)
                    .ThenInclude(p=>p.UserType).Where(p => p.UserType.Position == template.position || p.AlternativeUsersTypes.Any(p=>p.UserType.Position == template.position)).ToListAsync();
            }
            else if (template.typeId != null)
            {
                users = await context.Users.Include(p => p.UserType).Include(u => u.Superiror).Include(p => p.AlternativeUsersTypes)
                    .ThenInclude(p => p.UserType).Where(p => p.UserType.UserTypeID == template.typeId || p.AlternativeUsersTypes.Any(p => p.UserType.UserTypeID == template.typeId)).ToListAsync();
            }
            else
            {
                return BadRequest();
            }

            if (users.Any())
            {
                var client = new SmtpClient();
                string NotiMessage;

                string messageForPlant = $"\nPlease log in into: {_appSettings.DigitalPIRUrl}\r\nIf you are external from COMPAS, log in into: https://ec2amaz-s74pd8m.compas-mexico.com:10300/DigitalPIR\r\n\r\nIf you don’t remember your user and/or password please contact to: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";

                string target = "(Control Number not found)";

                switch (template.notification.NotificationType)
                {
                    case "NotGood": NotiMessage = $"A new not good part was reported, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "PIR":
                        PIR pirRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (pirRelation != null)
                        {
                            target = $"({pirRelation.ControlNumber})";
                        }
                        NotiMessage = $"A new PIR {target}, was created, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "RevisionError":
                        PIR RevisionErrorrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (RevisionErrorrelation != null)
                        {
                            target = $"({RevisionErrorrelation.ControlNumber})";
                        }
                        NotiMessage = $"While a revision an error was found in a PIR {target}: {template.notification.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "RejectedPIR":
                        PIR RejectedPIRrelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (RejectedPIRrelation != null)
                        {
                            target = $"({RejectedPIRrelation.ControlNumber})";
                        }
                        NotiMessage = $"A PIR {target} was rejected: {template.notification.Message}, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "LimitDate":
                        PIR LimitDaterelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (LimitDaterelation != null)
                        {
                            target = $"({LimitDaterelation.ControlNumber})";
                        }
                        NotiMessage = $"A PIR {target} which is out of time with no movement, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "ForRevision":
                        PIR ForRevisionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (ForRevisionRelation != null)
                        {
                            target = $"({ForRevisionRelation.ControlNumber})";
                        }
                        NotiMessage = $"the PIR {target} has been sent to supplier for revision, you can check this in the DigitalPIR system" + messageForPlant; break;

                    case "ForRevisionMC":
                        PIR ForRevisionMCRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (ForRevisionMCRelation != null)
                        {
                            target = $"({ForRevisionMCRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} has been sent to Mother Company Staff, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "MotherCOmpanyAware":
                        PIR relation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        NotiMessage = $"The Mother Company Staff is aware about the PIR {relation.ControlNumber}" + messageForPlant;
                        break;

                    case "TicketAccepted":
                        NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == template.notification.TargetRelation);
                        NotiMessage = $"The NG Ticket related to the part {ticket.Part} (by {ticket.MadeBy.DisplayName}) was ACCEPTED by the staff {template.notification.MadeBy} on DigitalPIR system" + messageForPlant;
                        break;

                    case "TicketRejection":
                        NGTicket ticketRej = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == template.notification.TargetRelation);
                        NotiMessage = $"The NG Ticket related to the part {ticketRej.Part} (by {ticketRej.MadeBy.DisplayName}) was REJECTED by the staff {template.notification.MadeBy} on DigitalPIR system" + messageForPlant;
                        break;
                    case "SortReportCreated":
                        SortReport report = await context.SortReports.FirstOrDefaultAsync(t => t.ReporttID == template.notification.TargetRelation);
                        NotiMessage = $"There is a new Sorting Report creted with the control number {report.ControlNumber} (by {template.notification.MadeBy}) and it was related to you on DigitalPIR system" + messageForPlant;
                        break;

                    case "CDCPDoc":
                        PIR CDCPDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (CDCPDocRelation != null)
                        {
                            target = $"({CDCPDocRelation.ControlNumber})";
                        }
                        NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                    case "CDCPDocRevition":
                        PIR CDCPDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (CDCPDocRevitionRelation != null && !CDCPDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({CDCPDocRevitionRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} CDCP documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                    case "PSDoc":
                        PIR PSDocRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PSDocRelation != null)
                        {
                            target = $"({PSDocRelation.ControlNumber})";
                        }
                        NotiMessage = $"The respective documentation was attached to the PIR {target}, you can check more in the DigitalPIR system" + messageForPlant; break;
                    case "PSDocRevition":
                        PIR PSDocRevitionRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PSDocRevitionRelation != null && !PSDocRevitionRelation.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({PSDocRevitionRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} PS documentation has been aproved and it's ready to start the parts shipment process, you can check more in the DigitalPIR system" + messageForPlant; break;
                    case "PartsSent":
                        PIR PartSentRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PartSentRelation != null && !PartSentRelation.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({PartSentRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} related parts have been shipped, you can check details in the DigitalPIR system" + messageForPlant; break;
                    case "StaffChanged":
                        PIR StaffChangedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (StaffChangedRelation != null)
                        {
                            target = $"({StaffChangedRelation.ControlNumber})";
                        }
                        NotiMessage = $"A new Staff has been assigned in the PIR {target}, you can check details in the DigitalPIR system" + messageForPlant; break;

                    case "PIRInformation":
                        PIR PIRInformationRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PIRInformationRelation != null)
                        {
                            target = $"({PIRInformationRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} has finished the Supplier Revision Succesfully, you can check more in the DigitalPIR system" + messageForPlant; break;

                    case "Possible PIR Reject":
                        PIR PossiblePIRRejectRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PossiblePIRRejectRelation != null)
                        {
                            target = $"({PossiblePIRRejectRelation.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} was rejected by the Staff {template.notification.MadeBy}, Reason: {template.notification.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                    case "PIR Rejection Denied":
                        PIR PIRRejectionDeniedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PIRRejectionDeniedRelation != null)
                        {
                            target = $"({PIRRejectionDeniedRelation.ControlNumber})";
                        }
                        NotiMessage = $"The General {template.notification.Message} reviewed the PIR Rejection in the PIR {target} and concluded that the rejection is not valid. You must continue with the PIR flow. Reason: {template.notification.Message}. You can check the details in the DigitalPIR system" + messageForPlant; break;

                    case "PIR Rejection Confirmed":
                        PIR PIRRejectionConfirmedRelation = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (PIRRejectionConfirmedRelation != null)
                        {
                            target = $"({PIRRejectionConfirmedRelation.ControlNumber})";
                        }
                        NotiMessage = $"The General {template.notification.MadeBy} reviewed the PIR Rejection in the PIR {target} and concluded that the rejection is valid. The PIR was canceled & no more actions are needed for it. You can check the details in the DigitalPIR system" + messageForPlant; break;
                    case "PIRCompleted":
                        PIR completedRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (completedRealtion != null && !completedRealtion.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({completedRealtion.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} has been marked as completed, you can check details in the DigitalPIR system" + messageForPlant; break;
                    case "Scrap Process":
                        PIR completedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (completedScrapRealtion != null && !completedScrapRealtion.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({completedScrapRealtion.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} has completed the Scrap process successfully, you can check details in the DigitalPIR system" + messageForPlant; break;
                    case "Scrap Process Started":
                        PIR startedScrapRealtion = await context.PIR.FirstOrDefaultAsync(t => t.PIRID == template.notification.TargetRelation);
                        if (startedScrapRealtion != null && !startedScrapRealtion.ControlNumber.IsNullOrEmpty())
                        {
                            target = $"({startedScrapRealtion.ControlNumber})";
                        }
                        NotiMessage = $"The PIR {target} has begun the Scrap process, you can check details in the DigitalPIR system" + messageForPlant; break;
                    case "PIRClosed":
                        NotiMessage = $"{template.notification.Message}, you can check details in the DigitalPIR system" + messageForPlant; break;
                    default: NotiMessage = $"You have a new notification in DigitalPIR system from the user {template.notification.MadeBy}" + messageForPlant; break;
                }


                try
                {
                    if (this._appSettings.Enviroment.production)
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                    }
                    else
                    {
                        await client.ConnectAsync(_emailConfiguration.SmtpServer, _emailConfiguration.Port, MailKit.Security.SecureSocketOptions.SslOnConnect);
                        await client.AuthenticateAsync(this._emailConfiguration.UserName, this._emailConfiguration.Password);
                    }

                    foreach (var user in users)
                    {
                        var _noti = new Notification
                        {
                            MadeBy = template.notification.MadeBy,
                            TargetRelation = template.notification.TargetRelation,
                            NotificationType = template.notification.NotificationType,
                            //Message = template.notification.Message,
                            Message = template.notification.Message,
                            Staff = user,
                            IsAccepted = template.notification.IsAccepted,
                            EntryDate = template.notification.EntryDate
                        };
                        context.Add(_noti);

                        if (_noti.Staff.Superiror != null && _noti.Staff.Superiror.UserID > 0)
                        {
                            await NotifySuperior(_noti.Staff.Superiror.UserID, _noti);
                        }

                        try
                        {
                            var emailMessage = new MimeMessage();
                            emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                            emailMessage.To.Add(MailboxAddress.Parse(user.Email));
                            emailMessage.Sender = MailboxAddress.Parse(_emailConfiguration.UserName);
                            emailMessage.Subject = "DigitalPIR@no-reply.com";
                            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {NotiMessage}" };
                            var response = await client.SendAsync(emailMessage);
                        }
                        catch (Exception ex)
                        {
                            error = true;
                            notsent++;
                        }
                    }
                }
                catch (Exception err)
                {
                    Console.WriteLine(err.Message);
                }
                finally
                {
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync(true);
                        client.Dispose();
                    }
                }
                
                await context.SaveChangesAsync();
            }
            else
            {
                return NotFound();
            }

            if (error)
            {

                return notsent==users.Count? StatusCode(StatusCodes.Status409Conflict, "No user was notified trough email") : StatusCode(StatusCodes.Status418ImATeapot,"Some users where not correctly notified through email");
            }

            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Put(NotificationsDTO notification)
        {
            Notification _noti = new Notification();
            _noti = mapper.Map<Notification>(notification);

            //_noti.Part = context.PartsMaster.FirstOrDefault(x => x.PartID == notification.PartId);

            _noti.Staff = context.Users.FirstOrDefault(x => x.UserID == notification.StaffId);
            _noti.EntryDate = notification.EntryDate;
            _noti.IsAccepted = notification.IsAccepted;
            _noti.MadeBy = notification.MadeBy;

            context.Entry(_noti).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getNotification", new { notificationId = _noti.NotificationID }, _noti);
        }

        [HttpPut("DeleteSpecificNotifications")]
        public async Task<ActionResult> DeleteSpecificNotifications(string type, int relation)
        {
            if (type == null)
                return BadRequest("Notification type can't be null");

            if (relation == 0)
                return BadRequest("Notification Relation can't be null or 0");

            var notifications = await context.Notifications.Where(n => n.NotificationType == type && n.TargetRelation == relation && n.IsAccepted == false).ToListAsync();

            if (notifications == null)
                return NotFound("No Active Notifications active found");

            foreach (var noti in notifications)
                noti.IsAccepted = true;

            await context.SaveChangesAsync();

            return Ok(notifications);
        }

        [HttpPatch]
        public async Task<ActionResult> ChangeState(PatchNotiState request)
        {
            var noti = await context.Notifications.FirstOrDefaultAsync(p => p.NotificationID == request.NotificationID);
            if(request.state == 0)
            {
                noti.IsAccepted = false;
            }
            else
            {
                noti.IsAccepted = true;
            }

            context.Entry(noti).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{notificationId}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int notificationId)
        {
            var notification = new Notification { NotificationID = notificationId };
            context.Remove(notification);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("ValidateMany")]
        public async Task<ActionResult> ValidateEmailes(ValidDto loop)
        {
            var users = new List<Models.Users>();
            bool error = false;
            int notgood = 0;

            if (loop.position != null)
            {
                users = await context.Users.Include(p => p.UserType).Where(p => p.UserType.Position == loop.position).ToListAsync();
            }
            else if (loop.typeId != null)
            {
                users = await context.Users.Include(p => p.UserType).Where(p => p.UserType.UserTypeID == loop.typeId).ToListAsync();
            }
            else
            {
                return BadRequest();
            }

            if (!users.Any())
            {
                return NotFound();
            }

            foreach (var user in users)
            {
                if(!await ValidateEmail(user.Email))
                {
                    error = true;
                    notgood++;
                }
            }

            if (error)
            {
                return notgood == users.Count ? StatusCode(StatusCodes.Status409Conflict, "No user was notified trough email") : StatusCode(StatusCodes.Status418ImATeapot, "Some users where not correctly notified through email");
            }

            return Ok();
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

        protected async Task NotifySuperior(int UserID, Notification notiOfSubordinate)
        {
            Models.Users Superior = await context.Users.FirstOrDefaultAsync(u => u.UserID == UserID);

            if (Superior == null)
                return;

            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            Notification notiOfSuperior = new Notification
            {
                MadeBy = notiOfSubordinate.MadeBy,
                TargetRelation = notiOfSubordinate.TargetRelation,
                NotificationType = notiOfSubordinate.NotificationType,
                Message = $"Your user {notiOfSubordinate.Staff.DisplayName} received a notification \"{notiOfSubordinate.Message}\"",
                Staff = Superior,
                IsAccepted = false,
                EntryDate = DateTime.Now
            };

            context.Notifications.Add(notiOfSuperior);
            await context.SaveChangesAsync();

            string NotiMessage = $"Your user {notiOfSubordinate.Staff.DisplayName} received a notification \"{notiOfSubordinate.Message}\", you can check more in the DigitalPIR system \n" +
                $"Please log in into: {_appSettings.DigitalPIRUrl}\r\n\r\nIf you don’t remember your user and/or password please contact: Eric.MontanezValadez@compas-mx.com \r\n\r\n" +
                "AVISO DE PRIVACIDAD: \r\nLos datos personales de los cuales Cooperation Manufacturing Plant Aguascalientes, S.A.P.I. de C.V. es responsable son procesados y manejados de conformidad " +
                "con las disposiciones y principios aplicables de la Ley Federal de Protección de Datos Personales en Posesión de Particulares y su Reglamento. COMPAS tomará todas las medidas necesarias " +
                "para proteger la información personal en los términos de dicha Ley. \r\nPara mayor información acerca del tratamiento y de los derechos que puede hacer valer, usted puede acceder al Aviso " +
                "de Privacidad completo solicitándolo al correo electrónico: Data.Privacy@compas-mx.com  \r\n \r\nPRIVACY NOTICE: \r\nThe personal data of which Cooperation Manufacturing Plant Aguascalientes, " +
                "S.A.P.I. de C.V. is responsible for, is processed and handled in accordance with the provisions and principles of the Data Protection Act and its Regulations. COMPAS will take all necessary " +
                "measures to protect personal information in the terms established by the Act. \r\nFor more information about the treatment and rights that you may exercise, you can request our complete " +
                "Privacy Notice to the email: Data.Privacy@compas-mx.com ";

            if (await ValidateEmail(Superior.Email))
            {
                try
                {

                    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                    emailMessage.To.Add(MailboxAddress.Parse(Superior.Email));
                    emailMessage.Subject = "DigitalPIR@no-reply.com";
                    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {notiOfSuperior.MadeBy} \n\n {NotiMessage}" };
                    client.Connect(_emailConfiguration.SmtpServer, _emailConfiguration.Port, SecureSocketOptions.None);
                    client.Send(emailMessage);
                    client.Disconnect(true);
                    client.Dispose();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }
    }

    public class PatchNotiState
    {
        public int NotificationID { get; set; }
        public int state { get; set; }
    }
}
