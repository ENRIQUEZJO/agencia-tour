using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class Tour
{
    [Key]
    public int TourId { get; set; }


    [Required]
    [StringLength(200)]
    public string Nombre { get; set; }


    [Display(Name = "País")]
    public int PaisId { get; set; }
    public Pais Pais { get; set; }


    [Display(Name = "Destino")]
    public int DestinoId { get; set; }
    public Destino Destino { get; set; }


    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; }


    [DataType(DataType.Time)]
    public TimeSpan Hora { get; set; }


    [Range(0, double.MaxValue)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }


    // Calculados (no mapeados a DB)
    [NotMapped]
    public decimal ITBIS => Math.Round(Precio * 0.18m, 2);


    [NotMapped]
    public int DuracionDias => Destino?.DuracionDias ?? 0;


    [NotMapped]
    public int DuracionHoras => Destino?.DuracionHoras ?? 0;


    [NotMapped]
    public DateTime FechaFin
    {
        get
        {
            var inicio = Fecha.Date + Hora;
            inicio = inicio.AddDays(DuracionDias).AddHours(DuracionHoras);
            return inicio;
        }
    }


    [NotMapped]
    public string Estado => FechaFin > DateTime.Now ? "Vigente" : "Expirado";
}