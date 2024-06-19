using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs.SortReportsDtos
{
    public class SortReportPaginationElementDto
    {
        public int ReporttID { get; set; }
        public SortReportStaffDto? PQAStaff { get; set; }
        public DateTime Date { get; set; }
        public SortReportSupplierDto? Supplier { get; set; }
        public string ControlNumber { get; set; }
        public int SortingMotive { get; set; }
        public Groups Group { get; set; } //
        public string SupplierStaffName { get; set; }
        public string SupplierStaffPhone { get; set; }
        public string SortingCompany { get; set; }
        public string SortingStaffName { get; set; }
        public string SortingStaffPhone { get; set; }
        public string InspectionReason { get; set; }
        public List<ReportEntryPaginationDto> ReportEntries { get; set; } = new List<ReportEntryPaginationDto>();
        public SortReportPIR? PIR { get; set; }
        public SortReportNGTicket? NGTicket { get; set; }
    }

    public class SortReportPIR
    {
        public int PIRID { get; set; }
        public string? ControlNumber { get; set; }
    }
    public class SortReportNGTicket
    {
        public int TicketID { get; set; }

        public string? ControlNumber { get; set; }
    }
}
