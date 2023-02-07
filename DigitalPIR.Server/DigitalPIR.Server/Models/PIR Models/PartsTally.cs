using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    [Owned]
    public class PartsTally
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //public int Id { get; set; }

        [Required]
        public int Inspected { get; set; }

        [Required]
        public int Reworked_Scraped { get; set; }

        [Required]
        public int Rejected { get; set; }

        [Required]
        public int Accepted { get; set; }
    }
}
