using Models;

namespace Utility {

    [IInjectable]
    public interface ISQLHelper
    {
        Task<IEnumerable<T>> GetSingleTableAsync<T>(string procedureName, object parameters = null);
        Task<T> GetSingleAsync<T>(string procedureName, object parameters = null);
        Task<bool> ExecuteAsync(string procedureName, object parameters = null);
        Task<IEnumerable<T>> GetMultipleTableAsync<T>(string procedureName, object parameters = null);
    }
}
