using Models;

namespace Utility {
    [IInjectable]
    public interface ISQLHelper{
        Task<IEnumerable<T>> GetSingleTableAsync<T>(string procedureName);
        Task<T> GetSingleTableAsync<T>(int id);
        Task ExecuteProcedureAsync<T>(string procedureName,T party);
    }
}
