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

        [ForeignKey("EDFID0")]
        public _8DFiles? D0 {get; set;}

        [ForeignKey("EDFID1")]
        public _8DFiles? D1 { get; set; }

        [ForeignKey("EDFID2")]
        public _8DFiles? D2 { get; set; }

        [ForeignKey("EDFID3")]
        public _8DFiles? D3 { get; set; }

        [ForeignKey("EDFID4")]
        public _8DFiles? D4 { get; set; }

        [ForeignKey("EDFID5")]
        public _8DFiles? D5 { get; set; }

        [ForeignKey("EDFID6")]
        public _8DFiles? D6 { get; set; }

        [ForeignKey("EDFID7")]
        public _8DFiles? D7 { get; set; }

        [ForeignKey("EDFID8")]
        public _8DFiles? D8 { get; set; }
    }
}
