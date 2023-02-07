using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class ContactGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContactGroupId { get; set; }

        public virtual ICollection<Users>? Contacts { get; set; }

        public string Description { get; set; }

        public int SupplierID { get; set; }
        public virtual Supplier Supplier { get; set; }
    }
}
