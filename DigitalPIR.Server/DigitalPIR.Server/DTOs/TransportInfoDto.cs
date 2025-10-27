namespace DigitalPIR.Server.DTOs
{
    public class TransporInfoDto
    {
        public int? PIRID { get; set; }
        public string? TransportNumber { get; set; }
        public string? ContainerNumber { get; set; }
        public string? TransportistName { get; set; }
        public string? TransportistLine { get; set; }
        public string? TransportistComments { get; set; }
    }
}