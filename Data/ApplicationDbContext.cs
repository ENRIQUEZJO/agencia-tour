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


        // Si quieres semilla de prueba puedes agregar aquí.
    }
}
