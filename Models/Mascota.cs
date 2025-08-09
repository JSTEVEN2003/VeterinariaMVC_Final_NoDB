using System.ComponentModel.DataAnnotations;

namespace VeterinariaMVC.Models
{
    public class Mascota
    {
        public int MascotaId { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string Raza { get; set; } = string.Empty;
        public int Edad { get; set; } = 0;

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = new Cliente();
    }
}
