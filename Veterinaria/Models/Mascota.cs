using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Models
{
    public class Mascota
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(2, ErrorMessage = "El nombre debe contener más de un caracter.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La especie es obligatoria.")]
        [MinLength(2, ErrorMessage = "La especie debe contener más de un caracter.")]
        public string Especie { get; set; }
        [Display(Name = "Fecha de nacimiento")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }
        [Display(Name = "Dueño")]
        public int DuenoId { get; set; }
        [Display(Name = "Dueño")]

        public Dueno? Dueno { get; set; }
        public List<Turno> Turnos { get; set; } = new();
    }
}
