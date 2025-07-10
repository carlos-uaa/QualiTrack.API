using DigitalPIR.Server.Models;

namespace DigitalPIR.Server.DTOs
{
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string SupplierNumber { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string SupplierName { get; set; } = string.Empty;
        public SupplierUserInfoDto WindowPerson { get; set; } = new SupplierUserInfoDto();
        public SupplierUserInfoDto CostumeService { get; set; } = new SupplierUserInfoDto();
        public SupplierUserInfoDto Manager { get; set; } = new SupplierUserInfoDto();
        public SupplierUserInfoDto Director { get; set; } = new SupplierUserInfoDto();

        public ContactGroupDto Contacts { get; set; } 
    }
}
