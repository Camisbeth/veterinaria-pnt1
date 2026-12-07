using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Models
{
    public class Veterinario : Persona
    {
        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        [MinLength(2, ErrorMessage = "La matrícula debe tener más de un caracter.")]
        public string Matricula { get; set; }
        public string? Especialidad { get; set; }
        public List<Turno> Turnos { get; set; } = new();

    }
}
