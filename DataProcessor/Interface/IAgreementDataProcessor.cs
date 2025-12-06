using Models;

namespace DataProcessor
{
    [IInjectable]
    public interface IAgreementDataProcessor
    {
        Task<IEnumerable<Agreement>> GetAllAgreements();
        Task<Agreement> GetAgreementById(int id);
        Task<Agreement> CreateAgreement(Agreement agreement);
        Task<bool> UpdateAgreement(Agreement agreement);
        Task<bool> DeleteAgreement(int id);
    }
}