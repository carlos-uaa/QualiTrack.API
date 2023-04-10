using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class Areas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AreaID { get; set; }

        [Required]
        public string Code { get; set; }

        [MaxLength(300)]
        [StringLength(300)]
        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}
