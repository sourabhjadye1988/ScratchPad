using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Utility;

namespace DataProcessor
{
    [Injectable("AssetDataProcessor", [EnvironmentType.Development, EnvironmentType.Testing, EnvironmentType.Production], ServiceLifetime.Singleton)]
    public class AssetDataProcessor : IAssetDataProcessor
    {
        private readonly ISQLHelper _sqlHelper;
        public AssetDataProcessor(ISQLHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }
        
        public async Task<IEnumerable<Asset>> GetAllAssets()
        {
            return await _sqlHelper.GetSingleTableAsync<Asset>("dbo.GetAllAssets");
        }

        public async Task<Asset> GetAssetById(int id)
        {
            return await _sqlHelper.GetSingleAsync<Asset>("dbo.GetAssetById", new { Id = id });
        }

        public async Task<Asset> CreateAsset(Asset asset)
        {
            var result = await _sqlHelper.GetSingleAsync<Asset>("dbo.UpsertAsset", new { Asset = JsonSerializer.Serialize(asset) });
            return result;
        }

        public async Task<bool> UpdateAsset(Asset asset)
        {
            return await _sqlHelper.ExecuteAsync("dbo.UpdateAsset", new { Asset = JsonSerializer.Serialize(asset) });
        }

        public async Task<bool> DeleteAsset(int id)
        {
            return await _sqlHelper.ExecuteAsync("dbo.DeleteAsset", new { Id = id });
        }
    }
}
