using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VeterinariaMVC.Data;
using VeterinariaMVC.Models;

namespace VeterinariaMVC.Controllers
{
    public class ClientesController : Controller
    {
        public IActionResult Index() => View(InMemorySeed.Clientes);

        public IActionResult Create() => View(new Cliente());

        [HttpPost]
        public IActionResult Create(Cliente modelo)
        {
            modelo.ClienteId = (InMemorySeed.Clientes.LastOrDefault()?.ClienteId ?? 0) + 1;
            InMemorySeed.Clientes.Add(modelo);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = InMemorySeed.Clientes.FirstOrDefault(x => x.ClienteId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Cliente modelo)
        {
            var idx = InMemorySeed.Clientes.FindIndex(x => x.ClienteId == modelo.ClienteId);
            if (idx >= 0) InMemorySeed.Clientes[idx] = modelo;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var item = InMemorySeed.Clientes.FirstOrDefault(x => x.ClienteId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = InMemorySeed.Clientes.FirstOrDefault(x => x.ClienteId == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = InMemorySeed.Clientes.FirstOrDefault(x => x.ClienteId == id);
            if (item != null) InMemorySeed.Clientes.Remove(item);
            return RedirectToAction(nameof(Index));
        }
    }
}
