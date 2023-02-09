using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class VehicleModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModelID { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string Description { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public virtual Company Company { get; set; }
    }
}
