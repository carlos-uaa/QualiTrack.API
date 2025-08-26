namespace DigitalPIR.Server.DTOs
{
    public class PartsDtoResponse
    {
        public UploadPartsResponse Resume { get; set; } = new UploadPartsResponse();
        public List<PartsDto> Parts { get; set; } = new List<PartsDto>();
    }
}
