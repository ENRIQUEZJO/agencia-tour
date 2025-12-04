using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http; // Necesario para IFormFile

namespace Agencias_de_tour.Models
{
    public class Tour
    {
        [Key]
        public int TourId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio"),
            Display(Name = "Nombre del Tour")]
        public string Nombre { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un país válido."), 
            Display(Name = "País")]
        public int PaisId { get; set; }
        public Pais? Pais { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un destino válido."), 
            Display(Name = "Destino")]
        public int DestinoId { get; set; }
        public Destino? Destino { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria"),
        DataType(DataType.Date),
        Display(Name = "Fecha de Inicio")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria"),
        DataType(DataType.Time), DisplayFormat(DataFormatString = "{0:hh\\:mm}", ApplyFormatInEditMode = true)]
        public TimeSpan Hora { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio"), Column(TypeName = "decimal(18,2)"), Display(Name = "Precio Base")]
        public decimal Precio { get; set; }

        [Column(TypeName = "decimal(18,2)"), Display(Name = "Impuesto (ITBIS)")]
        public decimal ITBIS { get; set; }

        [Display(Name = "Duración (Días)"), Required(ErrorMessage = "la duración de dias es obligatoria")]
        public int DuracionDias { get; set; }

        [Display(Name = "Duración (Horas)"),Required(ErrorMessage = "la duración es obligatoria")]
        public int DuracionHoras { get; set; }

        // PROPIEDADES PARA IMAGEN DEL TOUR 
        public string? ImagenUrl { get; set; } // Guarda la ruta relativa

        [NotMapped, Display(Name = "Subir Imagen del Tour"), Required(ErrorMessage = "la imagen es obligatoria")]
        public IFormFile? ImagenFile { get; set; }
        

        [Display(Name = "Fecha/Hora Fin"), Required(ErrorMessage = "la fecha y hora fin es obligatoria")]
        public DateTime FechaHoraFin { get; set; }

        [Display(Name = "Estado Actual")]
        public string? Estado { get; set; }
    }
}