namespace Models
{
    public class Party
    {
        public int Id { get; set; }
        public NameDetails Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public AddressDetails Address { get; set; }
        public ContactDetails Contact { get; set; }
        public PartyType Type { get; set; }

    }
}