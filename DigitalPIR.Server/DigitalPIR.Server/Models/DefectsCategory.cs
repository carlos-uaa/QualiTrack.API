using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class DefectsCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DefectID { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Description { get; set; } = "";

        public bool IsActive { get; set; }
    }
}
