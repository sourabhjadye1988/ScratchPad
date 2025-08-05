using Models;
using Microsoft.Extensions.DependencyInjection;

namespace DataProcessor
{
    [Injectable("PartyDataProcessor",[EnvironmentType.Mocking],ServiceLifetime.Singleton)]
    public class MockPartyDataProcessor : IPartyDataProcessor
    {
        private readonly List<Party> parties = new List<Party>();

        public Task<IEnumerable<Party>> GetAllParties()
        {
            return Task.FromResult<IEnumerable<Party>>(parties);
        }

        public Task<Party> GetPartyById(int id)
        {
            if (id <= 0)
            {
                return Task.FromResult(new Party
                {
                    Id = 0,
                    FirstName = "First Name",
                    LastName = "Last Name" ,
                    DateOfBirth = DateTime.Today,
                    StreetAddress = "Street",
                    City = "City",
                    State = "State",
                    PostalCode = "PostalCode",
                    Country = "Country" ,
                    Email = "Email",
                    AlternateMobileNumber = "AlternateMobileNumber",
                    PrimaryMobileNumber = "PrimaryMobileNumber",
                    //Type = PartyType.Tenent
                });
            }
            return Task.FromResult(parties.FirstOrDefault(p => p.Id == id));
        }

        public Task<Party> CreateParty(Party party)
        {
            party.Id = parties.Count > 0 ? parties.Max(p => p.Id) + 1 : 1;
            parties.Add(party);
            return Task.FromResult(party);
        }

        public async Task<bool> UpdateParty(Party party)
        {
            var existingParty = await GetPartyById(party.Id);
            if (existingParty != null)
            {
                existingParty.FirstName = party.FirstName;
                existingParty.LastName = party.LastName;
                existingParty.DateOfBirth = party.DateOfBirth;
                existingParty.StreetAddress = party.StreetAddress;
                existingParty.City = party.City;
                existingParty.State = party.State;
                existingParty.PostalCode = party.PostalCode;
                existingParty.Country = party.Country;
                existingParty.Email = party.Email;
                existingParty.AlternateMobileNumber = party.AlternateMobileNumber;
                existingParty.PrimaryMobileNumber = party.PrimaryMobileNumber;
                //existingParty.Type = party.Type;
            }
            return existingParty != null;
        }

        public async Task<bool> DeleteParty(int id)
        {
            var party = await GetPartyById(id);
            if (party != null)
            {
                parties.Remove(party);
            }
            return party != null;
        }
    }
}