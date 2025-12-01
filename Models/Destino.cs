using System.ComponentModel.DataAnnotations;

namespace Agencias_de_tour.Models
{
    public class Destino
    {
        [Key]
        public int DestinoId { get; set; }

        [Required]
        public string Nombre { get; set; }

        // FK
        public int PaisId { get; set; }
        public Pais Pais { get; set; }

        // Duración del tour
        public int DuracionDias { get; set; }
        public int DuracionHoras { get; set; }
    }
}
