using Models;
using Microsoft.Extensions.DependencyInjection;

namespace DataProcessor
{
    [Injectable("PartyDataProcessor",[EnvironmentType.Development,EnvironmentType.Staging],ServiceLifetime.Singleton)]
    public class PartyDataProcessorDev : IPartyDataProcessor
    {
        private readonly List<Party> parties = new List<Party>();

        public Task<IEnumerable<Party>> GetAllParties()
        {
            return Task.FromResult<IEnumerable<Party>>(parties);
        }

        public Party GetPartyById(int id)
        {
            if (id <= 0)
            {
                return new Party
                {
                    Id = 0,
                    Name = new NameDetails(){ FirstName = "First Name", LastName = "Last Name" },
                    DateOfBirth = DateTime.Today,
                    Address = new AddressDetails() { Street = "Street", City = "City", State = "State", PostalCode = "PostalCode", Country = "Country" },
                    Contact = new ContactDetails() { Email = "Email", AlternateMobileNumber = "AlternateMobileNumber", PrimaryMobileNumber = "PrimaryMobileNumber" },
                    Type = PartyType.Tenent
                };
            }
            return parties.FirstOrDefault(p => p.Id == id);
        }

        public void CreateParty(Party party)
        {
            party.Id = parties.Count > 0 ? parties.Max(p => p.Id) + 1 : 1;
            parties.Add(party);
        }

        public void UpdateParty(Party party)
        {
            var existingParty = GetPartyById(party.Id);
            if (existingParty != null)
            {
                existingParty.Name = party.Name;
                existingParty.DateOfBirth = party.DateOfBirth;
                existingParty.Address = party.Address;
                existingParty.Contact = party.Contact;
                existingParty.Type = party.Type;
            }
        }

        public void DeleteParty(int id)
        {
            var party = GetPartyById(id);
            if (party != null)
            {
                parties.Remove(party);
            }
        }
    }
}