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

        public PIR PIR { get; set; }

        public PartMaster Part { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public string AnalysisResponsable { get; set; }

        public Users Staff { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Required]
        public string Group { get; set; }

        public string Comments { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
