using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class AlertTimeLimit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AlertTimeID { get; set; }
        public string Concept { get; set; }

        public int? OnTime { get; set; }

        //public int? Delay { get; set; }

        public int? Overdue { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
