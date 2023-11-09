using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Timers;

namespace DigitalPIR.Server.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly DatabaseContext _context;

        public NotificationService(DatabaseContext ctx)
        {
            _context = ctx;
        }

        public void StartTimer()
        {
            var myTimer = new System.Timers.Timer(60 * 60 * 1000); //one hour in milliseconds 60 * 60 * 1000
            myTimer.Elapsed += new ElapsedEventHandler(EveryHour);
            myTimer.Start();
        }

        public void EveryHour(object src, ElapsedEventArgs e)
        {
            int id = 0;
            
        }
    }

    public interface INotificationService
    {
        void StartTimer();
    }
}
