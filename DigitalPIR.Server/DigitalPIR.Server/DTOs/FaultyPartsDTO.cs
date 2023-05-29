using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class FaultyPartsDTO
    {
        public int FaultyPartId { get; set; }
        public int PartID { get; set; }

        public int Quantity { get; set; }

        public string Area { get; set; }

        public ICollection<FileUpload>? Evidence { get; set; } = new List<FileUpload>();

        public bool NotifyPQA { get; set; }

        public int ModelID { get; set; }

        public bool IsActive { get; set; }
    }
}
