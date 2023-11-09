using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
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

        public async void EveryHour(object src, ElapsedEventArgs e)
        {
            int id = 0;
            var timeLimits = await _context.AlertTimeLimits.ToListAsync();
            var pirs = _context.PIR.Include(p=>p.MadeBy).Where(p => p.Date.Year == DateTime.Now.Year && p.IsActive == true && p.Status == 3).ToList();
            var tkts = _context.PIR.Where(p => p.Date.Year == DateTime.Now.Year && p.IsActive == true).ToList();

            foreach (var pir in pirs)
            {
                AlertTimeLimit times = new AlertTimeLimit();
                int timingStatus = 0;

                switch (pir.FollowUpStatus)
                {
                    case 0: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 1); break;
                    case 1: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 2); break;
                    case 2: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                    case 3:
                        if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                            times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 3);
                        else
                            times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 4);
                        break;
                    case 4:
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
                        times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 23); break;
                    case 7: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 2); break;
                    case 8: times = timeLimits.FirstOrDefault(a => a.AlertTimeID == 1); break;
                }

                if ((DateTime.Now - pir.LastMoveDate).TotalHours > times.Overdue)
                {
                    var _noti = new Notification
                    {
                        MadeBy = "System",
                        TargetRelation = pir.PIRID,
                        NotificationType = "LimitDate",
                        Message = $"The PIR {pir.ControlNumber} exceeded the deadline to return the material",
                        Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == pir.MadeBy.UserID),
                        IsAccepted = false,
                        EntryDate = DateTime.Now
                    };
                }
            }
        }
    }

    public interface INotificationService
    {
        void StartTimer();
    }
}
