using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class Supplier
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierID { get; set; }

        [Required]
        public string SupplierNumber { get; set; } = string.Empty;

        [Required]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        public string SupplierName { get; set; } = string.Empty;

        public SupplierUserInfo? WindowPerson { get; set; }
        public SupplierUserInfo? CostumeService { get; set; }
        public SupplierUserInfo? Manager { get; set; }
        public SupplierUserInfo? Director { get; set; }

        public ContactGroup? Contacts { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Users>? AdditionalWPsToBeNotified { get; set; } = new List<Users>();
    }
}
