using DigitalPIR.Server.Models.PIR_Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class FaultyPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FaultyPartId { get; set; }

        [Required]
        public PartMaster Part { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public string Area { get; set; }

        public ICollection<FileUpload>? Evidence { get; set; } = new List<FileUpload>();

        public bool NotifyPQA { get; set; } = false;
        
        [Required]
        public VehicleModel Model { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
