using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


    public DbSet<Pais> Paises { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<Tour> Tours { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pais>().HasData(
            new Pais { PaisId = 1, Nombre = "República Dominicana" },
            new Pais { PaisId = 2, Nombre = "México" },
            new Pais { PaisId = 3, Nombre= "Alemania"},
            new Pais { PaisId = 4, Nombre = "Francia" },
            new Pais { PaisId = 5, Nombre = "Lituania" },
            new Pais { PaisId = 6, Nombre = "Peru" },
            new Pais { PaisId = 7, Nombre = "Letonia" },
            new Pais { PaisId = 8, Nombre = "Colombia" }

        );

        modelBuilder.Entity<Destino>().HasData(
            new Destino { DestinoId = 1, Nombre = "Punta Cana", PaisId = 1, DuracionDias = 3, DuracionHoras = 5 },
            new Destino { DestinoId = 2, Nombre = "Cancún", PaisId = 2, DuracionDias = 4, DuracionHoras = 10 },
            new Destino { DestinoId = 3, Nombre = "Berlín", PaisId = 3, DuracionDias = 7, DuracionHoras = 8 },
            new Destino { DestinoId = 4, Nombre = "Paris", PaisId = 4, DuracionDias = 13, DuracionHoras = 8 },
            new Destino { DestinoId = 5, Nombre = "Vilna", PaisId = 5, DuracionDias = 8, DuracionHoras = 8 },
            new Destino { DestinoId = 6, Nombre = "Lima", PaisId = 6, DuracionDias = 5, DuracionHoras = 5 },
            new Destino { DestinoId = 7, Nombre = "Riga", PaisId = 7, DuracionDias = 30, DuracionHoras = 8 },
            new Destino { DestinoId = 8, Nombre = "Medellín", PaisId = 8, DuracionDias = 17, DuracionHoras = 8 }




        );

        modelBuilder.Entity<Tour>()
            .HasOne(t => t.Pais)
            .WithMany()
            .HasForeignKey(t => t.PaisId)
            .OnDelete(DeleteBehavior.Restrict); // ← ESTA LÍNEA ARREGLA EL ERROR

        base.OnModelCreating(modelBuilder);
    }


}
