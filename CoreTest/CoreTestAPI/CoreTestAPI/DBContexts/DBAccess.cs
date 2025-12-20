using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;




namespace CoreTestAPI.DBContexts
{
    public class DBAccess
    {
        private readonly IConfiguration _configuration;
        private readonly string _connection;

        public DBAccess(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = _configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connection);


    }
}
