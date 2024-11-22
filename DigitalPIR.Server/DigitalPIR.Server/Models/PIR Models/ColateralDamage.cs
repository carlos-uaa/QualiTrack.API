using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class ColateralDamage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ColateralDamageID { get; set; }
        public PartMaster Part { get; set; }
        public int QuantityDamaged { get; set; }
    }
}
