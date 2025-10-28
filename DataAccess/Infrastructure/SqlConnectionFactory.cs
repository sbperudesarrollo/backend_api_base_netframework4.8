using System;
using System.Configuration;
using System.Data.SqlClient;

namespace DataAccess.Infrastructure
{
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory()
            : this(ResolveConnectionString())
        {
        }

        public SqlConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("La cadena de conexion es obligatoria.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        private static string ResolveConnectionString()
        {
            var connection = ConfigurationManager.ConnectionStrings["ConnectionString"];
            if (connection == null || string.IsNullOrWhiteSpace(connection.ConnectionString))
            {
                throw new InvalidOperationException("No se encontro la cadena de conexion 'ConnectionString' en la configuracion.");
            }

            return connection.ConnectionString;
        }
    }
}
