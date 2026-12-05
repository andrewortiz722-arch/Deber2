
using Microsoft.AspNetCore.Mvc;
using Deber2.Services;

namespace Deber2.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly VehiculoService _service;

        public VehiculosController(VehiculoService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var vehiculos = await _service.ObtenerVehiculos();

            return View(vehiculos);
        }
    }
}
