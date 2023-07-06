using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class ResourceUri
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Uri { get; set; } = "";
        public string type { get; set; }
        public string Name { get; set; }

        //public int? PIRID { get; set; }
        //public PIR? PIR { get; set; }
    }
}
