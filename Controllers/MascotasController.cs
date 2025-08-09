using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VeterinariaMVC.Data;
using VeterinariaMVC.Models;

namespace VeterinariaMVC.Controllers
{
    public class MascotasController : Controller
    {
        public IActionResult Index() => View(InMemorySeed.Mascotas);

        public IActionResult Create()
        {
            ViewBag.Clientes = InMemorySeed.Clientes;
            return View(new Mascota());
        }

        [HttpPost]
        public IActionResult Create(Mascota modelo)
        {
            modelo.MascotaId = (InMemorySeed.Mascotas.LastOrDefault()?.MascotaId ?? 0) + 1;
            modelo.Cliente = InMemorySeed.Clientes.FirstOrDefault(c => c.ClienteId == modelo.ClienteId) ?? modelo.Cliente;
            InMemorySeed.Mascotas.Add(modelo);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = InMemorySeed.Mascotas.FirstOrDefault(x => x.MascotaId == id);
            if (item == null) return NotFound();
            ViewBag.Clientes = InMemorySeed.Clientes;
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Mascota modelo)
        {
            var idx = InMemorySeed.Mascotas.FindIndex(x => x.MascotaId == modelo.MascotaId);
            if (idx >= 0) {
                modelo.Cliente = InMemorySeed.Clientes.FirstOrDefault(c => c.ClienteId == modelo.ClienteId) ?? modelo.Cliente;
                InMemorySeed.Mascotas[idx] = modelo;
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = InMemorySeed.Mascotas.FirstOrDefault(x => x.MascotaId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = InMemorySeed.Mascotas.FirstOrDefault(x => x.MascotaId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = InMemorySeed.Mascotas.FirstOrDefault(x => x.MascotaId == id);
            if (item != null) InMemorySeed.Mascotas.Remove(item);
            return RedirectToAction(nameof(Index));
        }
    }
}
