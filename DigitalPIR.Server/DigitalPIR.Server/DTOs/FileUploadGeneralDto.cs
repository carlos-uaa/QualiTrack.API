namespace DigitalPIR.Server.DTOs
{
    public class FileUploadGeneralDto
    {
        public int FileUploadId { get; set; }
        public string? FileName { get; set; }
        public string? StorageFileName { get; set; }
        public string? ContentType { get; set; }
        public DateTime UploadDate { get; set; }
    }
}
