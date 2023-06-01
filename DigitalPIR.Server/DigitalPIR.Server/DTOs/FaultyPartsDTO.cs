using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class FaultyPartsDTO
    {
        public int FaultyPartId { get; set; }
        public int PartID { get; set; }

        public int Quantity { get; set; }

        public string AreaDetected { get; set; }

        public bool NotifyPQA { get; set; }
    }
}