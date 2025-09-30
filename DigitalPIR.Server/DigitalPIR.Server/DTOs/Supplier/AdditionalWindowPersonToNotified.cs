using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.DTOs.Supplier
{
    public class AdditionalWindowPersonToBeNotified: IValidatableObject
    {
        [Required(ErrorMessage = "Supplier ID is mandatory.")]
        [Range(1, int.MaxValue, ErrorMessage = "The Supplier ID must be greater than zero.")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "The list of user IDs is mandatory.")]
        [MinLength(1, ErrorMessage = "You must provide at least one user ID.")]
        public List<int> UserIds { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Validate duplicates
            if (UserIds != null && UserIds.Count != UserIds.Distinct().Count())
            {
                yield return new ValidationResult("The user list contains duplicate IDs.", new[] { nameof(UserIds) });
            }
        }
    }
}
