using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DigitalPIR.Server.DTOs
{
    public class PirDto
    {
        //public int? PIRID { get; set; }
        public string ControlNumber { get; set; }
        public int Status { get; set; }
        public int? CompanyID { get; set; }
        public int ModelID { get; set; }
        public string? PreviousPIR { get; set; }
        public DateTime Date { get; set; }
        public int MadeByUserID { get; set; }
        public int StaffUserID { get; set; }
        public int? CompanyStaffUserID { get; set; }
        public int? SupplierStaffUserID { get; set; }   
        public int? SupplierID { get; set; }
        public string PartsString { get; set; }
        public string? ColateralDamageString { get; set; }
        public PartsTallyDto TotalTally { get; set; }
        public int InspectionTime { get; set; }
        public int ReworkTime { get; set; }
        public int ProductionShutdown { get; set; }
        public int AdministrativeCharge { get; set; } = 1;
        public int? CategoryID { get; set; }
        public string? DefectDescription { get; set; }
        public string? OldFileIDs { get; set; }
        public string? Area { get; set; }
        public int ScrapAt { get; set; }
        public OverseasSupplierInformationDto? ShippingInformation { get; set; }
        public int Judgement { get; set; }

        public int? TicketID { get; set; }
        public string? TicketEvidence { get; set; }
        public string? TicketAttachments { get; set; }
    }
}
