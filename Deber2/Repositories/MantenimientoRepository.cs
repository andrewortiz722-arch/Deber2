
using Microsoft.Data.SqlClient;
using Deber2.Data;
using Deber2.Models;
using System.Data;

namespace Deber2.Repositories
{
    public class MantenimientoRepository
    {
        private readonly Conexion _conexion;

        public MantenimientoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // REGISTRAR
        public async Task Registrar(Mantenimiento mantenimiento)
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"
                INSERT INTO Mantenimientos
                (IdVehiculo, IdTipoMantenimiento, Fecha, Hora,
                 Kilometraje, Estado, Observaciones)
                VALUES
                (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora,
                 @Kilometraje, @Estado, @Observaciones)";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = mantenimiento.IdVehiculo;
            comando.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = mantenimiento.IdTipoMantenimiento;
            comando.Parameters.Add("@Fecha", SqlDbType.DateTime2).Value = mantenimiento.Fecha!.Value;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = mantenimiento.Hora!.Value;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = mantenimiento.Kilometraje;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = mantenimiento.Estado;

            comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                (object?)mantenimiento.Observaciones ?? DBNull.Value;

            await comando.ExecuteNonQueryAsync();
        }

        // CAMBIAR ESTADO
        public async Task CambiarEstado(int id, string estado)
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"
                UPDATE Mantenimientos
                SET Estado = @Estado
                WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = estado;

            await comando.ExecuteNonQueryAsync();
        }

        // ELIMINAR
        public async Task Eliminar(int id)
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = "DELETE FROM Mantenimientos WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await comando.ExecuteNonQueryAsync();
        }

        // OBTENER TODOS
        public async Task<List<Mantenimiento>> ObtenerTodos()
        {
            var lista = new List<Mantenimiento>();

            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento,
                       m.Fecha, m.Hora, m.Kilometraje, m.Estado,
                       m.Observaciones, v.Placa, t.Nombre
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                ORDER BY m.Fecha DESC";

            using var comando = new SqlCommand(sql, conexion);
            using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                lista.Add(new Mantenimiento
                {
                    Id = lector.GetInt32(0),
                    IdVehiculo = lector.GetInt32(1),
                    IdTipoMantenimiento = lector.GetInt32(2),
                    Fecha = lector.GetDateTime(3),
                    Hora = lector.GetTimeSpan(4),
                    Kilometraje = lector.GetInt32(5),
                    Estado = lector.GetString(6),
                    Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7),

                    Vehiculo = new Vehiculo
                    {
                        Placa = lector.GetString(8)
                    },

                    TipoMantenimiento = new TipoMantenimiento
                    {
                        Nombre = lector.GetString(9)
                    }
                });
            }

            return lista;
        }

        // OBTENER POR ID
        public async Task<Mantenimiento?> ObtenerPorId(int id)
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"
                SELECT Id, IdVehiculo, IdTipoMantenimiento,
                       Fecha, Hora, Kilometraje, Estado, Observaciones
                FROM Mantenimientos
                WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using var lector = await comando.ExecuteReaderAsync();

            if (await lector.ReadAsync())
            {
                return new Mantenimiento
                {
                    Id = lector.GetInt32(0),
                    IdVehiculo = lector.GetInt32(1),
                    IdTipoMantenimiento = lector.GetInt32(2),
                    Fecha = lector.GetDateTime(3),
                    Hora = lector.GetTimeSpan(4),
                    Kilometraje = lector.GetInt32(5),
                    Estado = lector.GetString(6),
                    Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7)
                };
            }

            return null;
        }

        // ACTUALIZAR
        public async Task Actualizar(Mantenimiento m)
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"
                UPDATE Mantenimientos SET
                    IdVehiculo = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha,
                    Hora = @Hora,
                    Kilometraje = @Kilometraje,
                    Estado = @Estado,
                    Observaciones = @Observaciones
                WHERE Id = @Id";

            using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;
            comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            comando.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            comando.Parameters.Add("@Fecha", SqlDbType.DateTime2).Value = m.Fecha!.Value;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora!.Value;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = m.Estado;

            comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                (object?)m.Observaciones ?? DBNull.Value;

            await comando.ExecuteNonQueryAsync();
        }
    }
}
