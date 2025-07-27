using Models;
using Microsoft.Extensions.DependencyInjection;
using Utility;
using System.Threading.Tasks;
using System.Text.Json;
namespace DataProcessor
{
    [Injectable("PartyDataProcessor",[EnvironmentType.Development,EnvironmentType.Testing,EnvironmentType.Production],ServiceLifetime.Singleton)]
    public class PartyDataProcessor : IPartyDataProcessor
    {
        private readonly ISQLHelper _sqlHelper;
        private readonly List<Party> parties = new List<Party>();

        public PartyDataProcessor(ISQLHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        public async Task<IEnumerable<Party>> GetAllParties()
        {
            return await _sqlHelper.GetSingleTableAsync<Party>("Party.GetAll");
        }

        public async Task<Party> GetPartyById(int id)
        {
            return await _sqlHelper.GetSingleAsync<Party>("Party.GetByFilter", new { Id = id });
        }

        public async Task<Party> CreateParty(Party party)
        {
            return await _sqlHelper.GetSingleAsync<Party>("Party.Upsert", new { Party = JsonSerializer.Serialize(party) });
        }

        public async Task<bool> UpdateParty(Party party)
        {
            return await _sqlHelper.ExecuteAsync("Party.Upsert", new { Party = JsonSerializer.Serialize(party) });
        }

        public async Task<bool> DeleteParty(int id)
        {
            return await _sqlHelper.ExecuteAsync("Party.Delete", new { Id = id });
        }
    }
}