using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyID { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [MaxLength(300)]
        [StringLength(300)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public virtual CompanyDataFlags Flags { get; set; }
    }
}
