using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs.ReporterDTOs
{
    public class GeneralPIRsDto
    {
        public int PIRID { get; set; }
        public string ControlNumber { get; set; }
        public int Status { get; set; }
        public int TimeStatus { get; set; }
        public string Defect { get; set; }
    }
}
