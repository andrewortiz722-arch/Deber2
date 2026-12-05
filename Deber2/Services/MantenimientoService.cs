
using Deber2.Models;
using Deber2.Repositories;

namespace Deber2.Services
{
    public class MantenimientoService
    {
        public async Task<Mantenimiento?> ObtenerPorId(int id)
        {
            return await _repository.ObtenerPorId(id);
        }
        public async Task Eliminar(int id)
        {
            await _repository.Eliminar(id);
        }
        public async Task CambiarEstado(int id, string estado)
        {
            await _repository.CambiarEstado(id, estado);
        }
        public async Task Actualizar(Mantenimiento mantenimiento)
        {
            await _repository.Actualizar(mantenimiento);
        }
        private readonly MantenimientoRepository _repository;

        public MantenimientoService(MantenimientoRepository repository)
        {
            _repository = repository;
        }

        public async Task Registrar(Mantenimiento mantenimiento)
        {
            await _repository.Registrar(mantenimiento);
        }

        public async Task<List<Mantenimiento>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }
    }
}
