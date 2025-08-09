using System;
using System.Collections.Generic;
using VeterinariaMVC.Models;

namespace VeterinariaMVC.Data
{
    public static class InMemorySeed
    {
        public static List<Cliente> Clientes { get; } = new List<Cliente>();
        public static List<Doctor> Doctores { get; } = new List<Doctor>();
        public static List<Mascota> Mascotas { get; } = new List<Mascota>();
        public static List<Cita> Citas { get; } = new List<Cita>();

        static InMemorySeed()
        {
            var c1 = new Cliente { ClienteId = 1, Nombre = "Juan Perez", Telefono = "8888-0000", Correo = "juan@example.com" };
            var c2 = new Cliente { ClienteId = 2, Nombre = "Ana Gomez", Telefono = "8777-1111", Correo = "ana@example.com" };
            Clientes.AddRange(new[] { c1, c2 });

            var d1 = new Doctor { DoctorId = 1, Nombre = "Dra. María", Especialidad = "Medicina General" };
            var d2 = new Doctor { DoctorId = 2, Nombre = "Dr. Carlos", Especialidad = "Cirugía" };
            Doctores.AddRange(new[] { d1, d2 });

            var m1 = new Mascota { MascotaId = 1, Nombre = "Firulais", Especie = "Perro", Raza = "Labrador", Edad = 4, ClienteId = 1, Cliente = c1 };
            var m2 = new Mascota { MascotaId = 2, Nombre = "Misu", Especie = "Gato", Raza = "Siames", Edad = 2, ClienteId = 2, Cliente = c2 };
            Mascotas.AddRange(new[] { m1, m2 });

            Citas.Add(new Cita { CitaId = 1, Fecha = DateTime.Today, Hora = new TimeSpan(9,0,0), Motivo = "Vacunación", MascotaId = 1, Mascota = m1, DoctorId = 1, Doctor = d1 });
            Citas.Add(new Cita { CitaId = 2, Fecha = DateTime.Today.AddDays(1), Hora = new TimeSpan(11,0,0), Motivo = "Chequeo", MascotaId = 2, Mascota = m2, DoctorId = 2, Doctor = d2 });
        }
    }
}
