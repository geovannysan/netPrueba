using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
namespace Infraestructura.Data
{
    public class AdoContex
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public AdoContex(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("NorwintConexion");
        }
        public IDbConnection GetConnectionString()=> new SqlConnection(_connectionString);
        
    }
}
