using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class ReviewedParts
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReviewdPartID { get; set; }

        public virtual PartMaster PartInfo { get; set; }

        public string? PDSN_RAN_VIN { get; set; }
        public string? VIN_TRIM { get; set; }
        public string? Order { get; set; }

        public virtual PartsTally Tally { get; set; }

        public int PIRID { get; set; }
        public virtual PIR PIR { get; set; }
    }
}
