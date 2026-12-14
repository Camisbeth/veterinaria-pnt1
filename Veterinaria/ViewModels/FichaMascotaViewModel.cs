using Veterinaria.Models;

namespace Veterinaria.ViewModels
{
    public class FichaMascotaViewModel
    {
        public string NombreMascota { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string NombreDueno { get; set; } = string.Empty;
        public string? TelefonoDueno { get; set; } 
        public List<Turno> Turnos { get; set; } = new();
    }
}
