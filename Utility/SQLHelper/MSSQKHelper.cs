using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Models;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
namespace Utility
{
    [Injectable("MSSQLHelper", [EnvironmentType.Development, EnvironmentType.Testing, EnvironmentType.Production], ServiceLifetime.Singleton)]
    public class MSSQLHelper : ISQLHelper
    {
        private readonly SqlConnection _dbConnection;

        public MSSQLHelper(IConfiguration configuration)
        {
            _dbConnection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<IEnumerable<T>> GetSingleTableAsync<T>(string procedureName, object parameters = null)
        {
            var result = await _dbConnection.QueryAsync<T>(procedureName, parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<T> GetSingleAsync<T>(string procedureName, object parameters = null)
        {
            var result = await _dbConnection.QueryAsync<T>(procedureName, parameters, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public async Task<bool> ExecuteAsync(string procedureName, object parameters = null)
        {
            var affectedRows = await _dbConnection.ExecuteAsync(procedureName, parameters, commandType: CommandType.StoredProcedure);
            return affectedRows > 0;
        }
        public async Task<IDictionary<Type, IEnumerable<object>>> GetMultipleTableAsync(string procedureName, object parameters = null, params Type[] types)
        {
            using (var multi = await _dbConnection.QueryMultipleAsync(procedureName, parameters, commandType: CommandType.StoredProcedure))
            {
                var result = new Dictionary<Type, IEnumerable<object>>();
                foreach (var type in types)
                {
                    result.Add(type, await multi.ReadAsync(type));
                }
                return result;
            }
        }
    }
}