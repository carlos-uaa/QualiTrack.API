using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace DigitalPIR.Server.Models
{
    public class PartMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PartID { get; set; }

        public Company Company { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string PartNumber { get; set; }

        [MaxLength(50)]
        [StringLength(50)]
        public string? AditionalPartNumber { get; set; }

        public VehicleModel? Model { get; set; }

        [ForeignKey("CompasStaff")]
        public int? CompasStaffUserID { get; set; }
        public Users? CompasStaff { get; set; }

        [ForeignKey("MotherCompanyStaff")]
        public int? MotherCompanyStaffUserID { get; set; }
        public Users? MotherCompanyStaff { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string PartDescription { get; set; }

        public Supplier? SupplierInfo { get; set; }

        public Plants? Plant { get; set; }

        [MaxLength(50)]
        [StringLength(50)]
        public string? Shop { get; set; }

        public bool IsActive { get; set; }
 
        public int? SupplierStaffID { get; set; }
        public Users? SupplierStaff { get; set; }
    }
}
