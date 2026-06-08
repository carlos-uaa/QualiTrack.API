using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalPIR.Server.Models
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        [Required]
        public Guid ID { get; set; }

        [Required]
        [MaxLength(100)]
        [StringLength(100)]
        public string UserPrincipalName { get; set; } 

        [Required]
        [MaxLength(100)]
        [StringLength(100)]
        public string DisplayName { get; set; }

        [Required]
        [MaxLength(100)]
        [StringLength(100)]
        public string? JobTitle { get; set; }

        [Required]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public int? UserTypeID { get; set; }

        public UserType? UserType { get; set; }

        public ICollection<RelationUsersUsersType>? AlternativeUsersTypes { get; set; }
        public ICollection<PartMaster>? UsersParts { get; set; }

        public bool IsActive { get; set; }

        public Users? Superiror { get; set; }
        public string? Password { get; set; }
    }
}
