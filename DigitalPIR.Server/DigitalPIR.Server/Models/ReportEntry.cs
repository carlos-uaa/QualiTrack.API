using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models
{
    public class ReportEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public DateTime DateRecived { get; set; }
        public DateTime InspectionBegining { get; set; }
        public DateTime InspectionEnding { get; set; }
        public DateTime DateDeliverd { get; set; }
        public bool Repetition { get; set; }
        public int InspectedMaterial { get; set; }
        public int MaterialOk { get; set; }
        public int MaterialNG { get; set; }
        public int MaterialRW { get; set; }
        public int PendingMat { get; set; }
        public int TotalOk { get; set; }
        public string PartDefect { get; set; }
        public string RAN { get; set; }
        public Areas? AreaDetected { get; set; }
        public string Inspector { get; set; }
    }
}
