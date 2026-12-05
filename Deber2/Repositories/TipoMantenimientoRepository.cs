
using Microsoft.Data.SqlClient;
using Deber2.Data;
using Deber2.Models;

namespace Deber2.Repositories
{
    public class TipoMantenimientoRepository
    {
        private readonly Conexion _conexion;

        public TipoMantenimientoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<TipoMantenimiento>> ObtenerTodos()
        {
            var lista = new List<TipoMantenimiento>();

            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = "SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre";

            using var comando = new SqlCommand(sql, conexion);
            using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                });
            }

            return lista;
        }
    }
}
