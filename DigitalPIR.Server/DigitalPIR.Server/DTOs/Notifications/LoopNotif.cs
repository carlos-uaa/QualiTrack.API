namespace DigitalPIR.Server.DTOs
{
    public class LoopNotif
    {
        public int? typeId { get; set; }
        public int? position { get; set; }
        public NotificacionWMessageDto notification { get; set; }
    }
}
