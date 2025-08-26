namespace DigitalPIR.Server.DTOs
{
    public class ErrorToUploadFileInfoDto
    {
        public string FileName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public List<ColumnsNotFoundDto> ColumnsNotFound { get; set; } = new List<ColumnsNotFoundDto>();
    }
}
