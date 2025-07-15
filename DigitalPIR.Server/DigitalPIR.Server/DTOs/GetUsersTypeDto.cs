namespace DigitalPIR.Server.DTOs
{
    public class GetUsersTypeDto
    {
        public int UserTypeID { get; set; }
        public string Description { get; set; }
        public int? WhenCanPirsBeSeen { get; set; }

        public int Position { get; set; }

        public int? RelationID { get; set; }

        public bool isPermited { get; set; }
       
        public bool IsActive { get; set; }
    }
}
