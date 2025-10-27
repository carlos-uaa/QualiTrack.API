using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class PIR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PIRID { get; set; }

        [Required]
        public string? ControlNumber { get; set; }

        [Required]
        public int Status { get; set; }

        public Company? Company { get; set; }

        public VehicleModel? Model { get; set; }

        public string? PreviousPIR { get; set; }
        public DateTime Date { get; set; }
        public DateTime LastMoveDate { get; set; }
        public DateTime LimitDate { get; set; }
        public DateTime _3rdLevelEscalationDate { get; set; } = DateTime.Now;

        public bool OutOfLimitNotified { get; set; } = false;

        public List<Users>? HistoryGroup { get; set; }
        public Users? MadeBy { get; set; }

        public Users? Staff { get; set; }

        public Users? CompanyStaff { get; set; }
        public Users? SupplierStaff { get; set; }

        public Supplier? Supplier { get; set; }

        public ICollection<ReviewedParts> Parts { get; set; } = new List<ReviewedParts>();
        public ICollection<ColateralDamage>? ColateralDamages { get; set; } = new List<ColateralDamage>();

        public PartsTally? TotalTally { get; set; }

        [Required]
        public int InspectionTime { get; set; }

        [Required]
        public int ReworkTime { get; set; }

        [Required]
        public int ProductionShutdown { get; set; }

        public int AdministrativeCharge { get; set; } = 1;

        public int? QuantityToCharge { get; set; }
        public int FollowUpStatus { get; set; }
        public List<PIRFollowUpLogs> FollowUpLogs { get; set; } = new List<PIRFollowUpLogs>();
        public int CloseType { get; set; }

        public DefectsCategory? Category { get; set; }

        public string? DefectDescription { get; set; }

        public ICollection<ResourceUri> Resources { get; set; } = new List<ResourceUri>();

        public string? Area { get; set; }

        public int? ScrapAt { get; set; }

        public OverseasSupplierInformation? ShippingInformation { get; set; }

        public int? Judgement { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<FileUpload> Attachments { get; set; } = new List<FileUpload>();
        public ICollection<FileUpload> RejectDocumentation { get; set; } = new List<FileUpload>();
        public ICollection<FileUpload>? RANWarranty { get; set; } = new List<FileUpload>();
        public DateTime? RANWarrantyDate { get; set; } = new DateTime();
        public ICollection<FileUpload>? Q3 { get; set; } = new List<FileUpload>();
        public DateTime? Q3Date { get; set; } = new DateTime();

        public _8D? Plan { get; set; }

        public ICollection<FileUpload>? Documentation { get; set; } = new List<FileUpload>();
        public string? DocumentationComments { get; set; } = null;

        public bool _3rdLevelEscalation { get; set; } = false;

        public Transport? Transport { get; set; }
        public NGTicket? Ticket { get; set; }

        public int LocalizationType { get; set; } = 0;
    }

    [Owned]
    public class Transport
    {
        public string TransportNumber { get; set; }
        public string ContainerNumber { get; set; }
        public string TransportistName { get; set; }
        public string TransportistLine { get; set; }
        public string? AdditionalComments { get; set; }
    }
}
