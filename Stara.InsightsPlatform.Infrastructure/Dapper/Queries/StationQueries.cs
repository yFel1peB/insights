using Dapper;
using Microsoft.Data.SqlClient;
using Stara.InsightsPlatform.Infrastructure.Dapper.Interfaces;

namespace Stara.InsightsPlatform.Infrastructure.Dapper.Queries
{
    public class StationQueries : IStationQueries
    {
        private readonly IConnectionFactory oleDbConnectionFactory;

        public StationQueries(IConnectionFactory oleDbConnectionFactory)
        {
            this.oleDbConnectionFactory = oleDbConnectionFactory;
        }

        public async Task<string> GetData(string station)
        {
            var query = @"
                SELECT
	            
	                FROM 
                ";

            try
            {
                using var connection = this.oleDbConnectionFactory.CreateSqlConnection();

                var parameters = new
                {
                    ESTACAO = station
                };

                var rawResult = await connection.QueryFirstOrDefaultAsync<dynamic>(query, parameters);

                return rawResult.ESTACAO;
            }
            catch (SqlException ex)
            {
                //logger.LogError(
                //    "Erro ao executar Query ." +
                //    "\nCódigo do erro: {ErrorCode}" +
                //    "\nMensagem do erro: {Message}", ex.SqlState, ex.Message);
                throw new Exception(ex.Message);
            }
        }
    }
}