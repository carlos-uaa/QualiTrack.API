namespace DigitalPIR.Server.DTOs
{
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string SupplierNumber { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string SupplierName { get; set; } = string.Empty;

        public ContactGroupDto Contacts { get; set; } 
    }
}
