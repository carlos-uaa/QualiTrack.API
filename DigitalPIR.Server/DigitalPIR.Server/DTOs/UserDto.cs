namespace DigitalPIR.Server.DTOs
{
    public class UserDto
    {
        public int UserID { get; set; }

        public Guid ID { get; set; }

        public string? UserPrincipalName { get; set; }

        public string DisplayName { get; set; }

        public string JobTitle { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public int? Superior { get; set; }

        public int UserTypeID { get; set; }
        public bool IsActive { get; set; } = true;
        public List<int>? AlternativeUserTypeList { get; set; } = new List<int>();   
    }
}
