using Microsoft.Extensions.DependencyInjection;
using Models;
using Utility;
namespace DataProcessor
{
    [Injectable("LookupDataProcessor", [EnvironmentType.Development, EnvironmentType.Testing, EnvironmentType.Production], ServiceLifetime.Singleton)]
    public class LookupDataProcessor : ILookupDataProcessor {
        private readonly ISQLHelper _sqlHelper;
        public LookupDataProcessor(ISQLHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        public Task<IEnumerable<LookupItem>> GetLookupItems(string lookupType)
        {
            return _sqlHelper.GetSingleTableAsync<LookupItem>("Lookup.GetByType", new { Type = lookupType });
        }
    }
}