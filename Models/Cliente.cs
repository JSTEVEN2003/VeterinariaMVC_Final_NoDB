using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VeterinariaMVC.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;
        public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
    }
}
