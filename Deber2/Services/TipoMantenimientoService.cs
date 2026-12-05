
using Deber2.Models;
using Deber2.Repositories;

namespace Deber2.Services
{
    public class TipoMantenimientoService
    {
        private readonly TipoMantenimientoRepository _repository;

        public TipoMantenimientoService(TipoMantenimientoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TipoMantenimiento>> ObtenerTipos()
        {
            return await _repository.ObtenerTodos();
        }
    }
}
