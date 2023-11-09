using DigitalPIR.Server.Models.PIR_Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models
{
    public class SortReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReporttID { get; set; }

        public Users PQAStaff { get; set; }
        public DateTime Date { get; set; }
        public Supplier Supplier { get; set; }
        public string ControlNumber { get; set; }
        public int SortingMotive { get; set; }
        public Groups? Group { get; set; } //
        public string? SupplierStaffName { get; set; }
        public string? SupplierStaffPhone { get; set; }
        public string SortingCompany { get; set; }
        public string? SortingStaffName { get; set; }
        public string? SortingStaffPhone { get; set; }
        public string InspectionReason { get; set; }
        public List<ReportEntry> ReportEntries { get; set; }
        public bool IsActive { get; set; } = true;
        public int Status { get; set; } 
        public PIR? PIR { get; set; }
        public NGTicket? NGTicket { get; set; }
    }
}
