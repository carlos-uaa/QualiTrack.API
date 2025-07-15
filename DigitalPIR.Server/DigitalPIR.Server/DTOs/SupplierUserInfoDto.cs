namespace DigitalPIR.Server.DTOs
{
    public class SupplierUserInfoDto
    {
        public int SupplierUserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}