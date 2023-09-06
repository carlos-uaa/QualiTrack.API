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

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;
        private readonly EmailConfiguration _emailConfiguration;

        public NotificationsController(DatabaseContext context, IMapper mapper, EmailConfiguration emailConfiguration)
        {
            this.context = context;
            this.mapper = mapper;
            this._emailConfiguration = emailConfiguration;
        }

        [HttpGet]
        public async Task<ActionResult<List<Notification>>> Get()
        {
            return await context.Notifications.Include(u=> u.Staff).ToListAsync();
            //return await context.Notifications.ToListAsync();
        }

        [HttpGet("{userID}", Name = "getNotification")]
        public async Task<ActionResult<List<Notification>>> Get(int userID)
        {
           return await context.Notifications.Where(x => x.Staff.UserID == userID).Include(p=>p.Staff).ToListAsync();
        }

        [HttpGet("LimitsPIR")]
        public async Task<ActionResult<int>> CheckLimitDates()
        {
            Models.Users staff = new Models.Users();
            int notified = 0;
            Notification _noti = new Notification();

            string NotiMessage = "A PIR which is related to you is out of time with none movement, you can check more in the DigitalPIR system";

            string FollowStatus = "";

            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            try
            {
                foreach (var pir in context.PIR.Where(p => p.OutOfLimitNotified == false)
                        .Include(p => p.MadeBy))
                {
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

                        //try
                        //{

                        //    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                        //    emailMessage.To.Add(MailboxAddress.Parse(staff.Email));
                        //    emailMessage.Subject = "DigitalPIR@no-reply.com";
                        //    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {_noti.Message}" };
                        //    client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                        //    client.Send(emailMessage);
                        //    client.Disconnect(true);
                        //    client.Dispose();

                        //}
                        //catch (Exception ex)
                        //{
                        //    return StatusCode(500, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
                        //}
                    }
                    else
                    {
                        switch (pir.FollowUpStatus)
                        {
                            case 0: FollowStatus = "Created"; break;
                            case 1: FollowStatus = "Revision (COMPAS)"; break;
                            case 2: FollowStatus = $"Creation of PS Documentation"; break;
                            case 3: FollowStatus = $"Sent to {pir.Supplier.SupplierName}"; break;
                            case 4: FollowStatus = "Ready to send Parts"; break;
                            case 5: FollowStatus = "Sent parts"; break;
                            case 6: FollowStatus = "Completed"; break;
                            case 7: FollowStatus = "Sent to Revision(COMPAS)"; break;
                            case 8: FollowStatus = "Returned"; break;
                            case 9: FollowStatus = "Rejected"; break;
                            case 10: FollowStatus = "Creation of CDCP Documentation"; break;
                        }

                        _noti = new Notification
                        {
                            MadeBy = "System",
                            TargetRelation = pir.PIRID,
                            NotificationType = "LimitDate",
                            Message = $"The PIR {pir.ControlNumber} exceeded the deadline in the status {FollowStatus}",
                            Staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == pir.MadeBy.UserID),
                            IsAccepted = false,
                            EntryDate = DateTime.Now

                        };

                        //try
                        //{

                        //    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                        //    emailMessage.To.Add(MailboxAddress.Parse(_noti.Staff.Email));
                        //    emailMessage.Subject = "DigitalPIR@no-reply.com";
                        //    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {_noti.Message}" };
                        //    client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                        //    client.Send(emailMessage);
                        //    client.Disconnect(true);
                        //    client.Dispose();

                        //}
                        //catch (Exception ex)
                        //{
                        //    return StatusCode(500, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
                        //}
                    }

                    context.Notifications.Add(_noti);
                    await context.SaveChangesAsync();

                    pir.OutOfLimitNotified = true;

                    context.PIR.Entry(pir).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                    notified++;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
            
            return notified;
        }

        [HttpPost]
        public async Task<ActionResult> Post(NotificationsDTO notification)
        {
            Models.Users staff = new Models.Users();

            string NotiMessage = "";

            staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == notification.StaffId);

            if (staff == null)
                return NotFound();

            var _noti = new Notification
            {
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                NotificationType = notification.NotificationType,
                Staff = staff,
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate
            };


            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            switch (_noti.NotificationType)
            {
                case "NotGood": NotiMessage = "A new not good part was reported to you, you can check more in the DigitalPIR system"; break;

                case "PIR": NotiMessage = $"A new PIR was created and related to you, you can check more in the DigitalPIR system"; break;

                case "RevisionError": NotiMessage = $"While a revision an error was found in a PIR which is related to you: {_noti.Message}, you can check more in the DigitalPIR system"; break;

                case "RejectedPIR": NotiMessage = $"A PIR related to you was rejected: {_noti.Message}, you can check more in the DigitalPIR system"; break;

                case "LimitDate": NotiMessage = $"A PIR which is related to you is out of time with none movement, you can check more in the DigitalPIR system"; break;

                case "ForRevision": NotiMessage = $"You were selected to make the revision of a PIR, you can check this in the DigitalPIR system"; break;

                case "ForRevisionMC": NotiMessage = $"You have a new PIR to make a revision, you can check more in the DigitalPIR system"; break;

                case "MotherCOmpanyAware": NotiMessage = $"The Mother Company Staff is aware about the PIR"; break;

                case "TicketAccepted":
                    NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticket.Part} (by {ticket.MadeBy.DisplayName}) was ACCEPTED by the staff {_noti.MadeBy} on DigitalPIR system"; 
                    break;
                
                case "TicketRejection":
                    NGTicket ticketRej = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == _noti.TargetRelation);
                    NotiMessage = $"The NG Ticket related to the part {ticketRej.Part} (by {ticketRej.MadeBy.DisplayName}) was REJECTED by the staff {_noti.MadeBy} on DigitalPIR system";
                    break;

                default: NotiMessage = $"You have a new notification in DgitalPIR system from the user {_noti.MadeBy}"; break;
            }

            //try
            //{

            //    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
            //    emailMessage.To.Add(MailboxAddress.Parse(_noti.Staff.Email));
            //    emailMessage.Subject = "DigitalPIR@no-reply.com";
            //    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {NotiMessage}" };
            //    client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
            //    client.Send(emailMessage);
            //    client.Disconnect(true);
            //    client.Dispose();

            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
            //}

            context.Add(_noti);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getNotification", new { notificationId = _noti.NotificationID }, _noti);
        }

        [HttpPost("WithMessage")]
        public async Task<ActionResult> CreateWithMessage (NotificacionWMessageDto notification)
        {
            Models.Users staff = new Models.Users();

            string NotiMessage = "";

            staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == notification.StaffId);

            if (staff == null)
                return NotFound();

            var _noti = new Notification
            {
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                NotificationType = notification.NotificationType,
                Message = notification.Message,
                Staff = staff,
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate
            };

            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            switch (_noti.NotificationType)
            {
                case "NotGood": NotiMessage = "A new not good part was reported to you, you can check more in the DigitalPIR system"; break;

                case "PIR": NotiMessage = $"A new PIR was created and related to you, you can check more in the DigitalPIR system"; break;

                case "RevisionError": NotiMessage = $"While a revision an error was found in a PIR which is related to you: {_noti.Message}, you can check more in the DigitalPIR system"; break;

                case "RejectedPIR": NotiMessage = $"A PIR related to you was rejected: {_noti.Message}, you can check more in the DigitalPIR system"; break;

                case "LimitDate": NotiMessage = $"A PIR which is related to you is out of time with none movement, you can check more in the DigitalPIR system"; break;

                case "ForRevision": NotiMessage = $"You were selected to make the revision of a PIR, you can check this in the DigitalPIR system"; break;

                case "ForRevisionMC": NotiMessage = $"You have a new PIR to make a revision, you can check more in the DigitalPIR system"; break;

                default: NotiMessage = $"You have a new notification in DgitalPIR system from the user {_noti.MadeBy}"; break;
            }

            //try
            //{

            //    emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
            //    emailMessage.To.Add(MailboxAddress.Parse(staff.Email));
            //    emailMessage.Subject = "DigitalPIR@no-reply.com";
            //    emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = $"Notification By: {_noti.MadeBy} \n\n {NotiMessage}" };
            //    client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
            //    client.Send(emailMessage);
            //    client.Disconnect(true);
            //    client.Dispose();

            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
            //}

            context.Add(_noti);
            await context.SaveChangesAsync();
            return Ok(_noti);
        }

        [HttpPost("Many")]
        public async Task<ActionResult> CreateMany(LoopNotif template)
        {
            var users = new List<Models.Users>();

            if (template.position != null)
            {
                users = await context.Users.Include(p => p.UserType).Where(p => p.UserType.Position == template.position).ToListAsync();
            }
            else if (template.typeId != null)
            {
                users = await context.Users.Include(p => p.UserType).Where(p => p.UserType.UserTypeID == template.typeId).ToListAsync();
            }
            else
            {
                return BadRequest();
            }

            if (users.Any())
            {
                foreach(var user in users)
                {
                    var _noti = new Notification
                    {
                        MadeBy = template.notification.MadeBy,
                        TargetRelation = template.notification.TargetRelation,
                        NotificationType = template.notification.NotificationType,
                        Message = template.notification.Message,
                        Staff = user,
                        IsAccepted = template.notification.IsAccepted,
                        EntryDate = template.notification.EntryDate
                    };
                    context.Add(_noti);
                }
                await context.SaveChangesAsync();
            }
            //else
            //{
            //    return NotFound();
            //}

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
    }

    public class PatchNotiState
    {
        public int NotificationID { get; set; }
        public int state { get; set; }
    }
}
