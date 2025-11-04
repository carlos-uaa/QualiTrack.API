namespace DigitalPIR.Server.DTOs.PIRs
{
    public class AzureFilesRelationDTO
    {
        public int pirId { get; set; }
        public List<string> azureFiles { get; set; }
    }
}