using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Models;

namespace Veterinaria.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Dueno> Duenos { get; set; }
        public DbSet<Veterinario> Veterinarios { get; set; }
        public DbSet<Turno> Turnos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Turno>()
                .HasOne(t => t.Veterinario)
                .WithMany(v => v.Turnos)
                .HasForeignKey(t => t.VeterinarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Dueno>().HasData(
                new Dueno { Id = 1, Nombre = "Laura", Apellido = "Gómez", Dni = "30111222", Telefono = "1155550001" },
                new Dueno { Id = 2, Nombre = "Martín", Apellido = "Pérez", Dni = "28333444" }
                );

            builder.Entity<Veterinario>().HasData(
                new Veterinario { Id = 3, Nombre = "Santiago", Apellido = "Crippa", Dni = "40333555", Especialidad = "Gatos", Matricula = "MK90013" },
                new Veterinario { Id = 4, Nombre = "Camila", Apellido = "Coré", Dni = "38999000", Especialidad = "Perros", Matricula = "MK13242" }
                );

            builder.Entity<Mascota>().HasData(
                new Mascota { Id = 1, DuenoId = 1, FechaNacimiento = new DateTime(2020, 5, 10), Especie = "Gato", Nombre = "Bruce Wayne" },
                new Mascota { Id = 2, DuenoId = 2, FechaNacimiento = new DateTime(2020, 12, 1), Especie = "Perro", Nombre = "Sansa" },
                new Mascota { Id = 3, DuenoId = 1, FechaNacimiento = new DateTime(2025, 6, 12), Especie = "Gato", Nombre = "Antonia" }
                );

            builder.Entity<Turno>().HasData(
                new Turno { Id = 1, VeterinarioId = 3, MascotaId = 1, FechaHora = new DateTime(2026, 12, 15, 10, 0, 0), Motivo = "Consulta" },
                new Turno { Id = 2, VeterinarioId = 4, MascotaId = 2, FechaHora = new DateTime(2026, 6, 21, 10, 0, 0), Motivo = "Vacunación" }
                );
        }
    }
}
