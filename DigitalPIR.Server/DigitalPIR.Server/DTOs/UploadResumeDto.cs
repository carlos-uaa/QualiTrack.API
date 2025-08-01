namespace DigitalPIR.Server.DTOs
{
    public class UploadResumeDto
    {
        public int NewUsersCount { get; set; } = 0;
        public int NewUsersTypeCount { get; set; } = 0;
        public int NotFoundPartsCount { get; set; } = 0;
        public int PartsBindingCorrectlyCount { get; set; } = 0;
        public int SupplierInfoNotFoundCount { get; set; } = 0;
        public List<string>? NotFoundParts { get; set; } = new List<string>();
    }
}
