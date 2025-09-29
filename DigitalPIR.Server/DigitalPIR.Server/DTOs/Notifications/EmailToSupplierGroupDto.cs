using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Server.DTOs.Notifications
{
    public class EmailToSupplierGroupDto
    {
        [Required(ErrorMessage = "SupplierID is obligatory.")]
        [Range(1, int.MaxValue, ErrorMessage = "SupplierID must be greater that 0.")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Notification is obligatory.")]
        public NotificacionWMessageDto Notification { get; set; }

    }
}


