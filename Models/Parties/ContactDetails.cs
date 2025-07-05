using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class ContactDetails
    {
        [Required]
        public string PrimaryMobileNumber { get; set; }
        public string AlternateMobileNumber { get; set; }
        public string Email { get; set; }
    }
}