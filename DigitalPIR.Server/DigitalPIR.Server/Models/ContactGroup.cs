using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalPIR.Server.Models
{
    public class ContactGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContactGroupId { get; set; }

        public ICollection<Users>? Contacts { get; set; }
        public ICollection<OutsideContacts>? OutsideContacts { get; set; }

        public string Description { get; set; }

        public int SupplierID { get; set; }

        [JsonIgnore]
        public Supplier Supplier { get; set; }
    }
}
