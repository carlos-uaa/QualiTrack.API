using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class RevisionDates
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RevisionDateID { get; set; }
        public int RevisionNumber { get; set; }
        public DateTime LastRevision { get; set; }
        public DateTime NextRevision { get; set; }
    }
}
