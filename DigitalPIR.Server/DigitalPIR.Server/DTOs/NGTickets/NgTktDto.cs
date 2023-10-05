
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class NgTktDto
    {
        public int TicketID { get; set; }

        public string? ControlNumber { get; set; }

        public string? Part { get; set; }
        public string? Model { get; set; }

        public UsrPrtStsResp? MadeBy { get; set; }
        public UsrPrtStsResp? Staff { get; set; }
        public List<UsrPrtStsResp>? To { get; set; }

        public int Judgement { get; set; }

        public int Status { get; set; }
        public DateTime? JudgeDate { get; set; } = DateTime.Now;
        public DateTime? MovePartsDate { get; set; } = DateTime.Now;
        public PIR? PIR { get; set;}
    }

}
