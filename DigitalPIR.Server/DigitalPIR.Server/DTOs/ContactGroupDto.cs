using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class ContactGroupDto
    {
        public ICollection<int>? Contacts { get; set; }

        public string? Description { get; set; }
    }
}
