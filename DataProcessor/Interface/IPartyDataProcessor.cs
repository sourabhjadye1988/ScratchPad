using Models;

namespace DataProcessor
{
    [IInjectable]
    public interface IPartyDataProcessor
    {
        Task<IEnumerable<Party>> GetAllParties();
        Task<Party> GetPartyById(int id);
        Task<Party> CreateParty(Party party);
        Task<bool> UpdateParty(Party party);
        Task<bool> DeleteParty(int id);
    }
}