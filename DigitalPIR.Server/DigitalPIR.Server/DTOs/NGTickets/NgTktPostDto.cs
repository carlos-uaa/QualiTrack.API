namespace DigitalPIR.Server.DTOs
{
    public class NgTktPostDto
    {
        public int? TicketID { get; set; }

        public string? Part { get; set; }
        public string? ControlNumber { get; set; }
        public string? Model { get; set; }

        public IFormFile? Evidence { get; set; }
        public bool RemEvid { get; set; } = false;

        public IFormFile? File4M { get; set; }
        public bool RemF4M { get; set; } = false;

        public List<IFormFile>? Attachments { get; set; }

        public int? MadeBy { get; set; }
        public int? Staff { get; set; }
        public int? Lider { get; set; }
        public List<int>? To { get; set; }

        public int Judgement { get; set; }

        public int Status { get; set; }
        public DateTime? JudgeDate { get; set; } = DateTime.Now;
        public DateTime? MovePartsDate { get; set; } = DateTime.Now;
    }
}
