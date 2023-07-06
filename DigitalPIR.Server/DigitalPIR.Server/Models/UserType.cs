using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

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

        public int Position { get; set; }

        public int? RelationID { get; set; }

        [Required]
        public bool IsActive { get; set; }

    }
}
