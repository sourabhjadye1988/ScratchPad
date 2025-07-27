using Models;

namespace DataProcessor
{
    [IInjectable]
    public interface IAssetDataProcessor
    {
        Task<IEnumerable<Asset>> GetAllAssets();
        Task<Asset> GetAssetById(int id);
        Task<Asset> CreateAsset(Asset asset);
        Task<bool> UpdateAsset(Asset asset);
        Task<bool> DeleteAsset(int id);
    }
}