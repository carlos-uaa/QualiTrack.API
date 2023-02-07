using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class Plants
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlantID { get; set; }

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
    }
}
