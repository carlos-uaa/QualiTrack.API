using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class FaultyPartsDTO
    {
        public int FaultyPartId { get; set; }
        public int PIRID { get; set; }

        public int PartID { get; set; }

        public int Quantity { get; set; }

        public string AnalysisResponsable { get; set; }

        public int StaffID { get; set; }

        public DateTime EntryDate { get; set; }

        public string Group { get; set; }

        public string Comments { get; set; }
    }
}
