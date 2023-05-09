using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Cors;
using DocumentFormat.OpenXml.InkML;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public NotificationsController(DatabaseContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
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
            return await context.Notifications.Include(p=>p.Staff).Where(x => x.Staff.UserID == userID).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult> Post(NotificationsDTO notification)
        {
            Models.Users staff = new Models.Users();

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

            context.Add(_noti);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getNotification", new { notificationId = _noti.NotificationID }, _noti);
        }

        [HttpPost("WithMessage")]
        public async Task<ActionResult> CreateWithMessage (NotificacionWMessageDto notification)
        {
            Models.Users staff = new Models.Users();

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

            context.Add(_noti);
            await context.SaveChangesAsync();
            return Ok(_noti);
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
