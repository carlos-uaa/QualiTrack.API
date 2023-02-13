using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class PIR_EditionHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HistoryID { get; set; }
        public PIR Pir { get; set; }

        public Users EditedBy { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
