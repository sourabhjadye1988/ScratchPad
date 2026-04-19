using Models;

namespace Utility {

    [IInjectable]
    public interface ISQLHelper
    {
        Task<IEnumerable<T>> GetSingleTableAsync<T>(string procedureName, object parameters = null);
        Task<T> GetSingleAsync<T>(string procedureName, object parameters = null);
        Task<bool> ExecuteAsync(string procedureName, object parameters = null);
        Task<IDictionary<Type, IEnumerable<object>>> GetMultipleTableAsync(string procedureName, object parameters = null, params Type[] types);
    }
}
