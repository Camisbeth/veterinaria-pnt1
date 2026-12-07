namespace Veterinaria.Models
{
    public class Dueno : Persona
    {
        public List<Mascota> Mascotas { get; set; } = new();
    }
}
