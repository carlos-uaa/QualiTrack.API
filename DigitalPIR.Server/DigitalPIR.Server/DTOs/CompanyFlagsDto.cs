using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class CompanyFlagsDto
    {
        public bool UsesAditionalPartNumber { get; set; }
        public bool UsesShop { get; set; }
        public bool UsesMotherCompanyStaff { get; set; }
        public string? PositionName { get; set; }
        public bool UsesTRIM { get; set; }
        public bool UsesPIRExtraOptions { get; set; }
        public bool UsesReviewdPartsOrder { get; set; }
        public bool ShowsAdministrativeCharge { get; set; }
        public string DocumentationName { get; set; }
        public int? AlertID { get; set; }

    }
}
