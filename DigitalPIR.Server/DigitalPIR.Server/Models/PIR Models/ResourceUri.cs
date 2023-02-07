using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class ResourceUri
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Uri { get; set; } = null!;

        public int PIRID { get; set; }
        public virtual PIR PIR { get; set; }
    }
}
