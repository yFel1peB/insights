using System.Data;

namespace Stara.InsightsPlatform.Infrastructure.Dapper.Interfaces
{
    public interface IConnectionFactory
    {
        IDbConnection CreateSqlConnection();
    }
}