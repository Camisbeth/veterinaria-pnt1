using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Models
{
    public abstract class Persona
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(2, ErrorMessage = "El nombre debe tener más de un caracter.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [MinLength(2, ErrorMessage = "El apellido debe tener más de un caracter.")]
        public string Apellido { get; set; }
        public string NombreCompleto => $"{Apellido}, {Nombre}";
        [Required(ErrorMessage = "El dni es obligatorio.")]
        [RegularExpression(@"^\d{7,8}$", ErrorMessage = "El dni debe tener entre 7 a 8 digitos.")]
        public string Dni { get; set; }
        public string? Telefono { get; set; }
    }
}
