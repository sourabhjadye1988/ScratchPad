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
    [Injectable("MSSQLHelper", [EnvironmentType.Development, EnvironmentType.Testing, EnvironmentType.Staging, EnvironmentType.Production], ServiceLifetime.Singleton)]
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
            return await _dbConnection.QueryFirstOrDefaultAsync<T>(procedureName, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}