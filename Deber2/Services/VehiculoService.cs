
using Deber2.Models;
using Deber2.Repositories;

namespace Deber2.Services
{
    public class VehiculoService
    {
        private readonly VehiculoRepository _repository;

        public VehiculoService(VehiculoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Vehiculo>> ObtenerVehiculos()
        {
            return await _repository.ObtenerTodos();
        }
    }
}
