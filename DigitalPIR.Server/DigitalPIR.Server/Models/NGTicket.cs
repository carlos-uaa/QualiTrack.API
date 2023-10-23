using DigitalPIR.Server.Models.PIR_Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Server.Models
{
    public class NGTicket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketID { get; set; }

        public string? ControlNumber { get; set; }

        public string? Part { get; set; }
        public string? Model { get; set; }

        public ResourceUri? Evidence { get; set; }
        public FileUpload? File4M { get; set; }

        public List<FileUpload>? Attachments { get; set; }

        public List<FileUpload>? RejectionEvidence { get; set; }

        public Users? MadeBy { get; set; }
        public Users? Staff { get; set; }
        public Users? Lider { get; set; }
        public List<Users>? To { get; set; }

        public int Judgement { get; set; }

        public int Status { get; set; }
        public DateTime? JudgeDate { get; set; } = DateTime.Now;
        public DateTime? MovePartsDate { get; set; } = DateTime.Now;

        public string? Reason { get; set; }

        public int? PIRID { get; set; }
        public PIR PIR { get; set; } = null;

        public bool IsActive { get; set; } = true;

    }
}
