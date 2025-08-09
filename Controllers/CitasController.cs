using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VeterinariaMVC.Data;
using VeterinariaMVC.Models;
using System;

namespace VeterinariaMVC.Controllers
{
    public class CitasController : Controller
    {
        public IActionResult Index() => View(InMemorySeed.Citas);

        public IActionResult Create()
        {
            ViewBag.Mascotas = InMemorySeed.Mascotas;
            ViewBag.Doctores = InMemorySeed.Doctores;
            return View(new Cita { Fecha = DateTime.Today, Hora = TimeSpan.Zero });
        }

        [HttpPost]
        public IActionResult Create(Cita modelo)
        {
            modelo.CitaId = (InMemorySeed.Citas.LastOrDefault()?.CitaId ?? 0) + 1;
            modelo.Mascota = InMemorySeed.Mascotas.FirstOrDefault(m => m.MascotaId == modelo.MascotaId) ?? modelo.Mascota;
            modelo.Doctor = InMemorySeed.Doctores.FirstOrDefault(d => d.DoctorId == modelo.DoctorId) ?? modelo.Doctor;
            InMemorySeed.Citas.Add(modelo);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = InMemorySeed.Citas.FirstOrDefault(x => x.CitaId == id);
            if (item == null) return NotFound();
            ViewBag.Mascotas = InMemorySeed.Mascotas;
            ViewBag.Doctores = InMemorySeed.Doctores;
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Cita modelo)
        {
            var idx = InMemorySeed.Citas.FindIndex(x => x.CitaId == modelo.CitaId);
            if (idx >= 0) {
                modelo.Mascota = InMemorySeed.Mascotas.FirstOrDefault(m => m.MascotaId == modelo.MascotaId) ?? modelo.Mascota;
                modelo.Doctor = InMemorySeed.Doctores.FirstOrDefault(d => d.DoctorId == modelo.DoctorId) ?? modelo.Doctor;
                InMemorySeed.Citas[idx] = modelo;
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = InMemorySeed.Citas.FirstOrDefault(x => x.CitaId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = InMemorySeed.Citas.FirstOrDefault(x => x.CitaId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = InMemorySeed.Citas.FirstOrDefault(x => x.CitaId == id);
            if (item != null) InMemorySeed.Citas.Remove(item);
            return RedirectToAction(nameof(Index));
        }

        // Provides events for FullCalendar via MVC action (used by calendar view)
        public IActionResult Events()
        {
            var events = InMemorySeed.Citas.Select(c => new {
                id = c.CitaId,
                title = (c.Mascota?.Nombre ?? "Cita") + " - " + (c.Doctor?.Nombre ?? ""),
                start = (c.Fecha.Date + c.Hora).ToString("o"),
                end = (c.Fecha.Date + c.Hora + TimeSpan.FromHours(1)).ToString("o")
            });
            return Json(events);
        }
    }
}
