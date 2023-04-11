using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.DTOs
{
    public class AreasDto
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}
