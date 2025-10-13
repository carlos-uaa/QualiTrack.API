using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Models
{
    public class UserType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserTypeID { get; set; }

        [Required]
        public string Description { get; set; }

        public Permits? PirPermits { get; set; }
        public Permits? _8DPermits { get; set; }
        public Permits? PartPermits { get; set; }
        public Permits? AreasPermits { get; set; }
        public Permits? CompaniesPermits { get; set; }
        public Permits? ContactsPermits { get; set; }
        public Permits? DefectsPermits { get; set; }
        public Permits? NgTicketsPermits { get; set; }
        public Permits? ModelsPermits { get; set; }
        public Permits? PlantsPermits { get; set; }
        public Permits? SupplierPermits { get; set; }
        public Permits? UsersPermits { get; set; }
        public Permits? UserTypesPermits { get; set; }
        public Permits? AlertTimePermits { get; set; }
        public Permits? LocationPermits { get; set; }
        public Permits? ReportPermits { get; set; }
        public Permits? GroupPermits { get; set; }

        public PirExtraPermits? PirExtras { get; set; }
        public PartStatusExtraPermits? PartStatusExtras { get; set; }
        public NgTicketsExtraPermits? NgTicketsExtras { get; set; }

        public DirectivesPermits? Directives { get; set; }

        public int? WhenCanPirsBeSeen { get; set; }

        public int Position { get; set; }

        public int? RelationID { get; set; }

        public bool isPermited { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public ICollection<RelationUsersUsersType>? AlternativeUsersTypes { get; set; }

    }

    [Owned]
    public class PirExtraPermits
    {
        public bool CanSendToStaff { get; set; }
        public bool CanAnalyzeStaff { get; set; }
        public bool CanUpdateTally { get; set; }
        public bool CanAnalyzeSupplier { get; set; }
        public bool CanUploadPartDocumentation { get; set; }
        public bool CanMarkAsSendParts { get; set; }
        public bool CanMarkAsPirComplete { get; set; }
        public bool CanMarkAsEscalation { get; set; }
        public bool CanAnalyze8DFiles { get; set; }
        public bool CanReviewDocumentation { get; set; }
        public bool CanChangeStaff { get; set; }
        public bool CanReviewStaffRejection { get; set; }
        public bool CanMarkAsScrapProcessCompleted { get; set; }
        public bool CanDownloadPir { get; set; }
    }

    [Owned]
    public class PartStatusExtraPermits
    {
        public bool CanMarkAsPartsMovedToReciving { get; set; }
        public bool CanMarkAsPartsPacked { get; set; }
        public bool CanUploadFiles { get; set; }
        public bool CanFillLocation { get; set; }
    }

    [Owned]
    public class NgTicketsExtraPermits
    {
        public bool CanAnalyzeNgTickets { get; set; }
        public bool CanMarkAsPartsMovedToWarehouse { get; set; }
    }

    [Owned]
    public class DirectivesPermits
    {
        public bool CanUpdateDates { get; set; }
    }
}
