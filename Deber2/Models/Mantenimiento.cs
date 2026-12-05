
using System.ComponentModel.DataAnnotations;

namespace Deber2.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione un vehículo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo válido.")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de mantenimiento.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo válido.")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "Seleccione la fecha del mantenimiento.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Mantenimiento), nameof(ValidarFecha))]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Seleccione una hora.")]
        [DataType(DataType.Time)]
        public TimeSpan? Hora { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "El kilometraje no puede ser negativo.")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "Seleccione un estado.")]
        [StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
        public string? Observaciones { get; set; }

        public Vehiculo? Vehiculo { get; set; }

        public TipoMantenimiento? TipoMantenimiento { get; set; }

        public static ValidationResult? ValidarFecha(DateTime? fecha)
        {
            if (fecha == null)
                return ValidationResult.Success;

            if (fecha.Value.Year < 1989 || fecha.Value.Year > 2100)
            {
                return new ValidationResult(
                    "El año debe estar entre 1989 y 2100.");
            }

            return ValidationResult.Success;
        }
    }
}
