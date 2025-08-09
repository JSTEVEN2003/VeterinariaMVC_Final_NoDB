using System;
using System.ComponentModel.DataAnnotations;

namespace VeterinariaMVC.Models
{
    public class Cita
    {
        public int CitaId { get; set; }
        [Required]
        public DateTime Fecha { get; set; } = DateTime.Today;
        [Required]
        public TimeSpan Hora { get; set; } = TimeSpan.Zero;
        public string Motivo { get; set; } = string.Empty;

        public int MascotaId { get; set; }
        public Mascota Mascota { get; set; } = new Mascota();

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = new Doctor();
    }
}
