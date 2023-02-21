using DigitalPIR.Server.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.DTOs
{
    public class PartMasterDto
    {

        public int PartID { get; set; }

        public Company Company { get; set; }

        public string PartNumber { get; set; }

        public string AditionalPartNumber { get; set; }

        public VehicleModel? Model { get; set; }

        public int CompasStaffUserID { get; set; }

        public Users CompasStaff { get; set; }

        public int MotherCompanyStaffUserID { get; set; }

        public Users MotherCompanyStaff { get; set; }

        public string PartDescription { get; set; }

        public Supplier SupplierInfo { get; set; }

        public Plants Plant { get; set; }

        public string Shop { get; set; }
    }
}
