namespace DigitalPIR.Server.DTOs
{
    public class ReviewedPartsDto
    {
        public int PartID { get; set; }

        public string? PDSN_RAN_VIN_TRIM { get; set; }
        public string? Order { get; set; }

        public PartsTallyDto Tally { get; set; }

    }
}
