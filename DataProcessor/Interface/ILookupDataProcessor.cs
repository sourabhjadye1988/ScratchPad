using Models;

namespace DataProcessor
{
    [IInjectable]
    public interface ILookupDataProcessor
    {
        Task<IEnumerable<LookupItem>> GetLookupItems(string lookupType);
    }
}