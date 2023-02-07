using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class PIR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PIRID { get; set; }

        [Required]
        public string ControlNumber { get; set; }

        [Required]
        public int Status { get; set; }

        public string PreviousPIR { get; set; } = "NEW";
        public DateTime Date { get; set; } = DateTime.Now;

        public virtual Users? MadeBy { get; set; }

        public virtual Users? Staff { get; set; }

        public virtual Users? CompanyStaff { get; set; }

        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<ReviewedParts> Parts { get; set; } = new List<ReviewedParts>();

        public virtual PartsTally TotalTally { get; set; }

        [Required]
        public int InspectionTime { get; set; }

        [Required]
        public int ReworkTime { get; set; }

        [Required]
        public int ProductionShutdown { get; set; }

        public int AdministrativeCharge { get; set; } = 1;

        public virtual DefectsCategory? Category { get; set; }

        [Required]
        public string DefectDescription { get; set; }

        public virtual ICollection<ResourceUri> Resources { get; set; } = new List<ResourceUri>();

        [Required]
        public string Area { get; set; }

        public int ScrapAt { get; set; }

        public virtual OverseasSupplierInformation? ShippingInformation { get; set; }

        public int PIR_Status { get; set; }
    }
}
