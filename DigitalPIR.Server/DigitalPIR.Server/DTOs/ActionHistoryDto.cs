using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class ActionHistoryDto
    {
        public int HistoryID { get; set; }
        public int PirID { get; set; }
        public int? EditedByID { get; set; }
        public int Type { get; set; } //User Permission Type
        public int ActionType { get; set; }
        public string? Message { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
