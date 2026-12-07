using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Models
{
    public class Turno
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria.")]
        public DateTime FechaHora { get; set; }
        [Required(ErrorMessage = "El motivo de la consulta es obligatorio.")]
        [MinLength(2, ErrorMessage = "El motivo debe tener más de un caracter.")]
        public string Motivo { get; set; }
        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }
        public int VeterinarioId { get; set; }
        public Veterinario? Veterinario { get; set; }
    }
}
