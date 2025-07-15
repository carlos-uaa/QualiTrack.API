namespace DigitalPIR.Server.DTOs
{
    public class ShortPartDto
    {
        public int PartID { get; set; }

        public CompanyPartDto Company { get; set; }

        public string PartNumber { get; set; }

        public string? AditionalPartNumber { get; set; }

        public ModelPartDto? Model { get; set; }

        public UserPartDto? CompasStaff { get; set; }
        public UserPartDto? SupplierStaff { get; set; }

        public UserPartDto? MotherCompanyStaff { get; set; }

        public string PartDescription { get; set; }

        public SupplierPartDto? SupplierInfo { get; set; }

        public PlantPartDto? Plant { get; set; }
    }


    public class CompanyPartDto
    {
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }
    }

    public class ModelPartDto
    {
        public string Code { get; set; }
    }

    public class UserPartDto
    {
        public int UserID { get; set; }
        public string DisplayName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public UtypePartDto UserType { get; set; }
    }

    public class UtypePartDto
    {
        public string Description { get; set; }
    }

    public class SupplierPartDto
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string CountryCode { get; set; }
        public string SupplierNumber { get; set; }
    }

    public class PlantPartDto
    {
        public string Code { get; set; }
    }
}
