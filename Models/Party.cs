namespace Models
{
    public class Party
    {
        public int Id { get; set; }

        #region Personal Details
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName => $"{FirstName} {LastName}";        
        public DateTime? DateOfBirth { get; set; }
        public int? Gender { get; set; }
        #endregion
        
        #region Address Details
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        #endregion

        #region Contact Details
        public string? PrimaryMobileNumber { get; set; }
        public string? AlternateMobileNumber { get; set; }
        public string? Email { get; set; }
        #endregion

        #region Identity Details
        public string? AadhaarNumber { get; set; }
        public string? PermanentAccountNumber { get; set; }
        public string? DriverLicenseNumber { get; set; }
        #endregion
        public int? PartyTypeId { get; set; }
        public string? PartyTypeLabel { get; set; }
        public int? AgreementId { get; set; }
    }
}