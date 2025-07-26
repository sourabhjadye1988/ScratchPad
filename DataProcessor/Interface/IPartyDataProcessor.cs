using Models;

namespace DataProcessor
{
    [IInjectable]
    public interface IPartyDataProcessor
    {
        Task<IEnumerable<Party>> GetAllParties();
        Party GetPartyById(int id);
        void CreateParty(Party party);
        void UpdateParty(Party party);
        void DeleteParty(int id);
    }
}