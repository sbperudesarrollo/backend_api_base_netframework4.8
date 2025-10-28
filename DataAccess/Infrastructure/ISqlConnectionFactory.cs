using System.Data.SqlClient;

namespace DataAccess.Infrastructure
{
    public interface ISqlConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
