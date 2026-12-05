
using Microsoft.Data.SqlClient;

namespace Deber2.Data
{
    public class Conexion
    {
        private readonly IConfiguration _configuration;

        public Conexion(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection ObtenerConexion()
        {
            string cadena = _configuration.GetConnectionString("DefaultConnection")!;
            return new SqlConnection(cadena);
        }
    }
}
