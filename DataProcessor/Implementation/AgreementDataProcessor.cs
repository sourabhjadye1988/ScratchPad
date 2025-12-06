using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Utility;

namespace DataProcessor
{
    [Injectable("AgreementDataProcessor", [EnvironmentType.Development, EnvironmentType.Testing, EnvironmentType.Production], ServiceLifetime.Singleton)]
    public class AgreementDataProcessor : IAgreementDataProcessor
    {
        private readonly ISQLHelper _sqlHelper;
        public AgreementDataProcessor(ISQLHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }
        public async Task<IEnumerable<Agreement>> GetAllAgreements()
        {
            return await _sqlHelper.GetSingleTableAsync<Agreement>("Agreement.GetAll");
        }

        public async Task<Agreement> GetAgreementById(int id)
        {
            return await _sqlHelper.GetSingleAsync<Agreement>("Agreement.GetByFilter", new { Id = id });
        }

        public async Task<Agreement> CreateAgreement(Agreement agreement)
        {
            return await _sqlHelper.GetSingleAsync<Agreement>("Agreement.Upsert", new { Agreement = JsonSerializer.Serialize(agreement) });
        }
        public async Task<bool> UpdateAgreement(Agreement agreement)
        {
            return await _sqlHelper.GetSingleAsync<bool>("Agreement.Upsert", new { Agreement = JsonSerializer.Serialize(agreement) });
        }

        public async Task<bool> DeleteAgreement(int id)
        {
            return await _sqlHelper.GetSingleAsync<bool>("Agreement.Delete", new { Id = id });
        }
    }
}