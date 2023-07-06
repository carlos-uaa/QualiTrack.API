using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class PrtStsRespDto
    {
        public int StatusID { get; set; }
        public PirPrtStsResp Pir { get; set; }
        public UsrPrtStsResp? Responsible { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public int StatusStep { get; set; }

        public List<FileUpload>? Files { get; set; }
    }

    public class PirPrtStsResp
    {
        public int PIRID { get; set; }
        public string? ControlNumber { get; set; }
        public int? ScrapAt { get; set; }
    }

    public class UsrPrtStsResp
    {
        public int UserID { get; set; }
        public string DisplayName { get; set; }
    }
}
