using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models
{
    public class RelationUsersUsersType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserID { get; set; }
        public Users User { get; set; }
        public int UserTypeID { get; set; }
        public UserType UserType { get; set; }

    }
}
