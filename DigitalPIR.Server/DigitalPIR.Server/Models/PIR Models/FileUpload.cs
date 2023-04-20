namespace DigitalPIR.Server.Models.PIR_Models
{
    public class FileUpload
    {
        public int FileUploadId { get; set; }
        public string? FileName { get; set; }
        public string? StorageFileName { get; set; }
        public string? ContentType { get; set; }
        public DateTime UploadDate { get; set; }
        public int? PirId { get; set; }
    }
}
