namespace DigitalPIR.Server.DTOs
{
    public class PrtStsDto
    {
        public int? StatusId { get; set; }
        public int Pir { get; set; }
        public string CtrlNmbr { get; set; }
        public int? Responsible { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int StatusStep { get; set; }

        public List<int>? FilesToDelete { get; set; }
        public List<IFormFile>? Files { get; set; }
    }
}
