using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class PirRespDto
    {
        public int PIRID { get; set; }

        public string? ControlNumber { get; set; }

        public CompanyPirResp Company { get; set; }

        public int Status { get; set; }

        public UsrPirResp MadeBy { get; set; }
        public UsrPirResp Staff { get; set; }

        public DateTime Date { get; set; }
        public DateTime LastMoveDate { get; set; }
        public DateTime LimitDate { get; set; }
        public DateTime _3rdLevelEscalationDate { get; set; } = DateTime.Now;

        public bool _3rdLevelEscalation { get; set; } = false;

        public int FollowUpStatus { get; set; }
        public int CloseType { get; set; }

        public int? ScrapAt { get; set; }

        public SuppPirResp? Supplier { get; set; }
        public NGTicket? Ticket { get; set; }
        public VehicleModel? Model { get; set; }
        public int LocalizationType { get; set; }
    }

    public class UsrPirResp
    {
        public int UserID { get; set; }
        public string DisplayName { get; set; }
    }

    public class CompanyPirResp
    {
        public int CompanyID { get; set; }
        public CompanyFlagsResp Flags { get; set; }
    }

    public class CompanyFlagsResp
    {
        public string DocumentationName { get; set; }

        public int AlertID { get; set; }
    }

    public class SuppPirResp
    {
        public int SupplierID { get; set; }
        public string SupplierNumber { get; set; }
        public string CountryCode { get; set; }
        public string SupplierName { get; set; }
    }
}
