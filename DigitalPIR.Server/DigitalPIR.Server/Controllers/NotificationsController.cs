using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly DatabaseContext context;

        public NotificationsController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Notification>>> Get()
        {
            return await context.Notifications.ToListAsync();
        }

        [HttpGet("{notificationId}", Name = "getNotification")]
        public async Task<ActionResult<Notification>> Get(int notificationId)
        {
            return await context.Notifications.FirstOrDefaultAsync(x => x.NotificationID == notificationId);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Notification notification)
        {
            context.Add(notification);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getNotification", new { modelId = notification.NotificationID }, notification);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Notification notification)
        {
            context.Entry(notification).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getNotification", new { notification = notification.NotificationID }, notification);
        }

        [HttpDelete("{notificationId}")]
        public async Task<ActionResult> Delete(int notificationId)
        {
            var notification = new Notification { NotificationID = notificationId };
            context.Remove(notification);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
