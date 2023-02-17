namespace DigitalPIR.Server.DTOs
{
    public class CompanyDto
    {
        public string CompanyName { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public CompanyFlagsDto Flags { get; set; }
    }
}
