using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VeterinariaMVC.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
