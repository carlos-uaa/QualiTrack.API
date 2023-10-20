using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class SortingReportDto
    {
        public int ReportID { get; set; }
        public int PQAStaffID { get; set; }
        public DateTime Date { get; set; }
        public int SupplierID { get; set; }
        public string ControlNumber { get; set; }
        public int SortingMotive { get; set; }
        public string Group { get; set; } 
        public string? SupplierStaffName { get; set; }
        public string? SupplierStaffPhone { get; set; }
        public string SortingCompany { get; set; }
        public string InspectionReason { get; set; }
        public List<ReportEntry> ReportEntries { get; set; }
        public int PIRID { get; set; }
        public int NGTicketID { get; set; }
    }
}
