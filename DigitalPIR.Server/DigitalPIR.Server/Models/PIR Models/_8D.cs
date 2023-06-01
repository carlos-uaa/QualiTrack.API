using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class _8D
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int status { get; set; } = 0;

        public FileUpload? InitialFile { get; set; }
        public FileUpload? FinalFile { get; set; }
    }
}
