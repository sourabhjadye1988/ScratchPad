namespace Models
{
    public class NameDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";

        // public NameDetails()
        // {
        //     FirstName = string.Empty;
        //     LastName = string.Empty;
        // }
    }
}