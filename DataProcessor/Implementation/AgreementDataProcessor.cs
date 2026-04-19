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
            var result = await _sqlHelper.GetMultipleTableAsync("Agreement.GetAll", null, typeof(Agreement), typeof(Asset), typeof(Party));
            var agreements = result[typeof(Agreement)].Cast<Agreement>().ToList();
            agreements.ForEach(agreement =>
            {
                agreement.Parties = result[typeof(Party)].Cast<Party>().Where(p => p.AgreementId == agreement.Id).ToList();
                agreement.Asset = result[typeof(Asset)].Cast<Asset>().FirstOrDefault(a => a.AgreementId == agreement.Id);
            });
            return agreements;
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