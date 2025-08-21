namespace DigitalPIR.Server.DTOs
{
    public class UploadPartsResponse
  
    {
        public bool Success { get; set; }
        public List<ColumnsNotFoundDto>? NotFoundColumns { get; set; } = new List<ColumnsNotFoundDto>();
        public int TotalUpdatedParts { get; set; } = 0;
        public int TotalInsertedParts { get; set; } = 0;
        public int TotalCreatedUsers { get; set; } = 0;
        public int TotalCreatedModels { get; set; } = 0;
        public int TotalCreatedPlants { get; set; } = 0;
        public int TotalCreatedSuppliers { get; set; } = 0;
        public int TotalSupplierStaffNotFound { get; set; } = 0;


    }
}
