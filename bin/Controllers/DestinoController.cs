using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Agencias_de_tour.Models;

namespace Agencias_de_tour.Controllers
{
    public class DestinoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DestinoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTA
        public IActionResult Index()
        {
            var destinos = _context.Destinos
                .Include(d => d.Pais)
                .ToList();

            return View(destinos);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre");
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Destino destino)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre");
                return View(destino);
            }

            _context.Destinos.Add(destino);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var destino = _context.Destinos.Find(id);
            if (destino == null) return NotFound();

            ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre", destino.PaisId);
            return View(destino);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Destino destino)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre", destino.PaisId);
                return View(destino);
            }

            _context.Destinos.Update(destino);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            var destino = _context.Destinos
                .Include(d => d.Pais)
                .FirstOrDefault(d => d.DestinoId == id);

            if (destino == null) return NotFound();

            return View(destino);
        }

        // DELETE POST
        [HttpPost]
        public IActionResult DeleteConfirmed(int destinoId)
        {
            var destino = _context.Destinos.Find(destinoId);

            if (destino == null) return NotFound();

            _context.Destinos.Remove(destino);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
