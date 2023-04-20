using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.Models
{
    public class UserType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserTypeID { get; set; }

        [Required]
        public string Description { get; set; }

        //public int PermitionType { get; set; }

        //public int? RelationID { get; set; }

        [Required]
        public bool IsActive { get; set; }

    }
}
