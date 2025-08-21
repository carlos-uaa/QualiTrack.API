namespace DigitalPIR.Server.DTOs
{
    public class PartsDto
    {
        public int PartID { get; set; }

        public int CompanyID { get; set; }

        public string PartNumber { get; set; }

        public string? AditionalPartNumber { get; set; }

        public int ModelID { get; set; }

        public int? StaffUserID { get; set; }

        public int? MotherCompanyStaffUserID { get; set; }
        public int? SupplierStaffId { get; set; }

        public string PartDescription { get; set; }

        public int? SupplierInfoID { get; set; }

        public int? PlantID { get; set; }

        public string? Shop { get; set; }

        public bool IsActive { get; set; } = true;
        public int SupplierStaffID { get; set; }
    }
}
