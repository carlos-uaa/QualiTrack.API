using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalPIR.Server.Models
{
    public class CompanyDataFlags
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DataFlagsSetID { get; set; }

        public bool UsesAditionalPartNumber { get; set; }
        public bool UsesShop { get; set; }
        public bool UsesMotherCompanyStaff { get; set; }
        public string? PositionName { get; set; }
        public bool UsesTRIM { get; set; }
        public bool UsesPIRExtraOptions { get; set; }
        public bool UsesReviewdPartsOrder { get; set; }
        public bool ShowsAdministrativeCharge { get; set; }
    }
}
