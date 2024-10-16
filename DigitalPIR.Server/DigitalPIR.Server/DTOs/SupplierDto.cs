using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string SupplierNumber { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string SupplierName { get; set; } = string.Empty;
        public SupplierUserInfo WindowPerson { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo CostumeService { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo Manager { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo Director { get; set; } = new SupplierUserInfo();

        public ContactGroupDto Contacts { get; set; } 
    }
}
