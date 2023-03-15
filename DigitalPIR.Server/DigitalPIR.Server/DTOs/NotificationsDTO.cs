namespace DigitalPIR.Server.DTOs
{
    public class NotificationsDTO
    {
        public int NotificationID { get; set; }

        public string? MadeBy { get; set; }

        public int TargetRelation { get; set; }

        public string NotificationType { get; set; }

        public int? StaffId { get; set; }

        public bool IsAccepted { get; set; } = false;

        public DateTime EntryDate { get; set; } = DateTime.Now;
    }
}
