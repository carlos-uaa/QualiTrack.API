namespace DigitalPIR.Server.DTOs.SortReportsDtos
{
    public class SortReportPaginationDto
    {
        public List<SortReportPaginationElementDto> SortReports { get; set; }
        public int TotalCount { get; set; }
    }
}
