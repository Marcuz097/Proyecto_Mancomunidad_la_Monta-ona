using System.ComponentModel.DataAnnotations;

namespace LaMontanona.Models
{
    public class QuejaDenuncia
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Tipo { get; set; } = "Queja";

        [Required, StringLength(150)]
        public string Asunto { get; set; } = "";

        [Required, StringLength(2000, MinimumLength = 10)]
        public string Descripcion { get; set; } = "";

        [StringLength(120)]
        public string? Nombre { get; set; }

        [StringLength(120)]
        public string? Correo { get; set; }

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        public string? Comunidad { get; set; }

        public bool Anonimo { get; set; }

        [Required, StringLength(30)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(2000)]
        public string? Respuesta { get; set; }

        public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaActualizacion { get; set; }
    }
}
