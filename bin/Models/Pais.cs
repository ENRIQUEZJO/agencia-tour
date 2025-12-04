using Agencias_de_tour.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


public class Pais
{
    [Key]
    public int PaisId { get; set; }


    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }


    public List<Destino> Destinos { get; set; }
}
