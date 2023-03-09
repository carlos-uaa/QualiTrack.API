namespace DigitalPIR.Server.DTOs
{
    public class PartsTallyDto
    {
        public int Inspected { get; set; }
        public int Reworked_Scraped { get; set; }
        public int Rejected { get; set; }
        public int Accepted { get; set; }
    }
}
