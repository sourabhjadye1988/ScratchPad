using Models;
namespace SiteUI.Shared
{
    public interface IPartyService
    {
        Task<Party[]> GetPartiesAsync();
        Task<Party> GetPartyAsync(int id);
        Task<Party> CreatePartyAsync(Party party);
        Task<Party> UpdatePartyAsync(Party party);
        Task DeletePartyAsync(int id);
    }
}