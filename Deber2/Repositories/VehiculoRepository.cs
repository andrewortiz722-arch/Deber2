
using Microsoft.Data.SqlClient;
using Deber2.Data;
using Deber2.Models;

namespace Deber2.Repositories
{
    public class VehiculoRepository
    {
        private readonly Conexion _conexion;

        public VehiculoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }


        public async Task<List<Vehiculo>> ObtenerTodos()
        {
            var lista = new List<Vehiculo>();

            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            System.Diagnostics.Debug.WriteLine("=== ENTRO A VEHICULOREPOSITORY ===");
            System.Diagnostics.Debug.WriteLine("BASE DE DATOS: " + conexion.Database);
            System.Diagnostics.Debug.WriteLine("SERVIDOR: " + conexion.DataSource);

            string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                   FROM Vehiculos
                   ORDER BY Id";

            using var comando = new SqlCommand(sql, conexion);
            using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                System.Diagnostics.Debug.WriteLine(
                    "VEHICULO ENCONTRADO: " + lector.GetString(1));

                lista.Add(new Vehiculo
                {
                    Id = lector.GetInt32(0),
                    Placa = lector.GetString(1),
                    Marca = lector.GetString(2),
                    Modelo = lector.GetString(3),
                    Anio = lector.GetInt32(4),
                    Kilometraje = lector.GetInt32(5)
                });
            }

            return lista;
        }

    }
}
