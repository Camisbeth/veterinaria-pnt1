using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Models
{
    public class Turno
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaHora { get; set; }
        [Required(ErrorMessage = "El motivo de la consulta es obligatorio.")]
        [MinLength(2, ErrorMessage = "El motivo debe tener más de un caracter.")]
        public string Motivo { get; set; }
        [Display(Name = "Mascota")]
        public int MascotaId { get; set; }
        public Mascota? Mascota { get; set; }
        [Display(Name = "Veterinario")]
        public int VeterinarioId { get; set; }
        public Veterinario? Veterinario { get; set; }
    }
}
