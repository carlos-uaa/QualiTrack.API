using Microsoft.AspNetCore.Mvc.Filters;

namespace DigitalPIR.Server.DTOs.ReporterDTOs
{
    public class ExcelReporterDto
    {
        public List<string>? PIR { get; set; } = new List<string>();
        public List<string>? ElaborationDate { get; set; } = new List<string>();
        public List<string>? MadeBy { get; set; } = new List<string>();
        public List<string>? Area { get; set; } = new List<string>();
        public List<string>? PartNumber { get; set; } = new List<string>();
        public List<string>? PartName { get; set; } = new List<string>();
        public List<string>? Defect { get; set; } = new List<string>();
        public List<string>? Supplier { get; set; } = new List<string>();
        public List<string>? Inspected { get; set; } = new List<string>();
        public List<string>? Reworked { get; set; } = new List<string>();
        public List<string>? NG { get; set; } = new List<string>();
        public List<string>? Staff { get; set; } = new List<string>();
        public List<string>? Date4D { get; set; } = new List<string>();
        public List<string>? Date8D { get; set; } = new List<string>();
        public List<string>? StartDateRevision { get; set; } = new List<string>();
        public List<string>? EndDateRevision { get; set; } = new List<string>();
        public List<string>? StageTimpRevision { get; set; } = new List<string>();
        public List<string>? TimeOutRevision { get; set; } = new List<string>();
        public List<string>? StartDateSupplier { get; set; } = new List<string>();
        public List<string>? EndDateSupplier { get; set; } = new List<string>();
        public List<string>? StageTimpSupplier { get; set; } = new List<string>();
        public List<string>? TimeOutSupplier { get; set; } = new List<string>();
        public List<string>? StartDateDocumentation { get; set; } = new List<string>();
        public List<string>? EndDateDocumentation { get; set; } = new List<string>();
        public List<string>? StageTimpDocumentation { get; set; } = new List<string>();
        public List<string>? TimeOutDocumentation { get; set; } = new List<string>();
        public List<string>? StartDateDocReview { get; set; } = new List<string>();
        public List<string>? EndDateDocReview { get; set; } = new List<string>();
        public List<string>? StageTimpDocReview { get; set; } = new List<string>();
        public List<string>? TimeOutDocReview { get; set; } = new List<string>();
        public List<string>? StartDateReadyToSend { get; set; } = new List<string>();
        public List<string>? EndDateReadyToSend { get; set; } = new List<string>();
        public List<string>? StageTimpReadyToSend { get; set; } = new List<string>();
        public List<string>? TimeOutReadyToSend { get; set; } = new List<string>();
        public List<string>? StartDatePartsSent { get; set; } = new List<string>();
        public List<string>? EndDatePartsSent { get; set; } = new List<string>();
        public List<string>? StageTimpPartsSent { get; set; } = new List<string>();
        public List<string>? TimeOutPartsSent { get; set; } = new List<string>();
        public List<string>? StartDateReadyToClose { get; set; } = new List<string>();
        public List<string>? EndDateReadyToClose { get; set; } = new List<string>();
        public List<string>? StageTimpReadyToClose { get; set; } = new List<string>();
        public List<string>? TimeOutReadyToClose { get; set; } = new List<string>();
        public List<string>? ClosedDate { get; set; } = new List<string>();
    }

}
