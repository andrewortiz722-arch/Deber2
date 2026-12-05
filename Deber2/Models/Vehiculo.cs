using System.ComponentModel.DataAnnotations;

namespace Deber2.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required]
        public string Marca { get; set; } = string.Empty;

        [Required]
        public string Modelo { get; set; } = string.Empty;

        [Range(1989, 2026,
            ErrorMessage = "El año de fabricación debe estar entre 1989 y 2026.")]
        public int Anio { get; set; }
        public int Kilometraje { get; set; }

        public ICollection<Mantenimiento> Mantenimientos { get; set; }
            = new List<Mantenimiento>();
    }
}