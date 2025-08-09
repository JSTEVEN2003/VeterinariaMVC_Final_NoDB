using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VeterinariaMVC.Data;
using VeterinariaMVC.Models;

namespace VeterinariaMVC.Controllers
{
    public class DoctoresController : Controller
    {
        public IActionResult Index() => View(InMemorySeed.Doctores);

        public IActionResult Create() => View(new Doctor());

        [HttpPost]
        public IActionResult Create(Doctor modelo)
        {
            modelo.DoctorId = (InMemorySeed.Doctores.LastOrDefault()?.DoctorId ?? 0) + 1;
            InMemorySeed.Doctores.Add(modelo);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = InMemorySeed.Doctores.FirstOrDefault(x => x.DoctorId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Doctor modelo)
        {
            var idx = InMemorySeed.Doctores.FindIndex(x => x.DoctorId == modelo.DoctorId);
            if (idx >= 0) InMemorySeed.Doctores[idx] = modelo;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = InMemorySeed.Doctores.FirstOrDefault(x => x.DoctorId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = InMemorySeed.Doctores.FirstOrDefault(x => x.DoctorId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = InMemorySeed.Doctores.FirstOrDefault(x => x.DoctorId == id);
            if (item != null) InMemorySeed.Doctores.Remove(item);
            return RedirectToAction(nameof(Index));
        }
    }
}
