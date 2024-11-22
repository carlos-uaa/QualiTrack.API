using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPIR.Server.DTOs
{
    public class ColateralDamageDto
    {
        public int PIRID { get; set; }
        public List<ColateralDamage> ColateralDamages { get; set; }
    }
}
