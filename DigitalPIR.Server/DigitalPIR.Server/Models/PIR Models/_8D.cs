using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DigitalPIR.Server.Models.PIR_Models
{
    public class _8D
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int status { get; set; } = 0;
        public DateTime? InitialUploadDate { get; set; } = new DateTime();
        public DateTime? FinalUploadDate { get; set; } = new DateTime();
        public FileUpload? InitialFile { get; set; }
        public FileUpload? FinalFile { get; set; }
    }
}
