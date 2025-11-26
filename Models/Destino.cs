using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class Destino
{
    [Key]
    public int DestinoId { get; set; }


    [Required]
    [StringLength(150)]
    public string Nombre { get; set; }


    [Display(Name = "País")]
    public int PaisId { get; set; }
    public Pais Pais { get; set; }


    [Range(0, 365)]
    public int DuracionDias { get; set; }


    [Range(0, 23)]
    public int DuracionHoras { get; set; }
}