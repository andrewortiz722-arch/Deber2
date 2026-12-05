
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Deber2.Models;
using Deber2.Services;

namespace Deber2.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly MantenimientoService _mantenimientoService;
        private readonly VehiculoService _vehiculoService;
        private readonly TipoMantenimientoService _tipoService;

        public MantenimientosController(
            MantenimientoService mantenimientoService,
            VehiculoService vehiculoService,
            TipoMantenimientoService tipoService)
        {
            _mantenimientoService = mantenimientoService;
            _vehiculoService = vehiculoService;
            _tipoService = tipoService;
        }

        // LISTAR MANTENIMIENTOS
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var mantenimientos = await _mantenimientoService.ObtenerTodos();

            return View(mantenimientos);
        }

        // MOSTRAR FORMULARIO DE CREACIÓN
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarListas();

            return View();
        }

        // REGISTRAR MANTENIMIENTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Mantenimiento mantenimiento)
        {
            var vehiculos = await _vehiculoService.ObtenerVehiculos();
            var tipos = await _tipoService.ObtenerTipos();

            if (!vehiculos.Any(v => v.Id == mantenimiento.IdVehiculo))
            {
                ModelState.AddModelError(
                    "IdVehiculo",
                    "El vehículo seleccionado no existe.");
            }

            if (!tipos.Any(t => t.Id == mantenimiento.IdTipoMantenimiento))
            {
                ModelState.AddModelError(
                    "IdTipoMantenimiento",
                    "El tipo seleccionado no existe.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas();

                return View(mantenimiento);
            }

            await _mantenimientoService.Registrar(mantenimiento);

            TempData["Mensaje"] = "Mantenimiento registrado correctamente.";

            return RedirectToAction("Crear");
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var mantenimiento = await _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
                return NotFound();

            await CargarListas();

            return View(mantenimiento);
        }

        // ACTUALIZAR MANTENIMIENTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Mantenimiento mantenimiento)
        {
            var existente = await _mantenimientoService.ObtenerPorId(mantenimiento.Id);

            if (existente == null)
                return NotFound();

            var vehiculos = await _vehiculoService.ObtenerVehiculos();
            var tipos = await _tipoService.ObtenerTipos();

            if (!vehiculos.Any(v => v.Id == mantenimiento.IdVehiculo))
            {
                ModelState.AddModelError(
                    "IdVehiculo",
                    "El vehículo seleccionado no existe.");
            }

            if (!tipos.Any(t => t.Id == mantenimiento.IdTipoMantenimiento))
            {
                ModelState.AddModelError(
                    "IdTipoMantenimiento",
                    "El tipo seleccionado no existe.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas();

                return View(mantenimiento);
            }

            await _mantenimientoService.Actualizar(mantenimiento);

            TempData["Mensaje"] = "Mantenimiento actualizado correctamente.";

            return RedirectToAction("Index");
        }

        // MOSTRAR CONFIRMACIÓN DE ELIMINACIÓN
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var mantenimiento = await _mantenimientoService.ObtenerPorId(id);

            if (mantenimiento == null)
                return NotFound();

            return View(mantenimiento);
        }

        // CONFIRMAR ELIMINACIÓN
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var existente = await _mantenimientoService.ObtenerPorId(id);

            if (existente == null)
                return NotFound();

            await _mantenimientoService.Eliminar(id);

            TempData["Mensaje"] = "Mantenimiento eliminado correctamente.";

            return RedirectToAction("Index");
        }

        // CAMBIAR ESTADO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            var estadosPermitidos = new[]
            {
                "Pendiente",
                "En proceso",
                "Finalizado",
                "Cancelado"
            };

            if (!estadosPermitidos.Contains(estado))
                return BadRequest();

            var existente = await _mantenimientoService.ObtenerPorId(id);

            if (existente == null)
                return NotFound();

            await _mantenimientoService.CambiarEstado(id, estado);

            TempData["Mensaje"] = "Estado actualizado correctamente.";

            return RedirectToAction("Index");
        }

        // CARGAR LISTAS DINÁMICAS PARA LOS DESPLEGABLES
        private async Task CargarListas()
        {
            var vehiculos = await _vehiculoService.ObtenerVehiculos();
            var tipos = await _tipoService.ObtenerTipos();

            ViewBag.Vehiculos = new SelectList(
                vehiculos,
                "Id",
                "Placa");

            ViewBag.Tipos = new SelectList(
                tipos,
                "Id",
                "Nombre");
        }
    }
}
