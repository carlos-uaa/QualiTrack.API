namespace DigitalPIR.Server.DTOs
{
    public class SupplierDto
    {
        public string SupplierNumber { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string SupplierName { get; set; } = string.Empty;

        public ContactGroupDto ContactGroup { get; set; } 
    }
}
