using Microsoft.Data.SqlClient;
using Stara.InsightsPlatform.Infrastructure.Dapper.Interfaces;
using System.Data;

namespace Stara.InsightsPlatform.Infrastructure.Dapper.ConnectionFactory
{
    public class ConnectionFactory : IConnectionFactory
    {
        private readonly string _sqlConnectionString;

        public ConnectionFactory(string sqlConnectionString)
        {
            _sqlConnectionString = sqlConnectionString;
        }

        public IDbConnection CreateSqlConnection()
        {
            var connection = new SqlConnection(_sqlConnectionString);
            connection.Open();
            return connection;
        }
    }

}