namespace Models
{
    public class NameDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";

        public NameDetails(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
}