using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgenciaTours.Controllers
{
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TourController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTA
        public IActionResult Index()
        {
            var tours = _context.Tours
                .Include(t => t.Pais)
                .Include(t => t.Destino)
                .ToList();

            return View(tours);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Paises = new SelectList(_context.Paises, "PaisId", "Nombre");
            ViewBag.Destinos = new SelectList(_context.Destinos, "DestinoId", "Nombre");

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Tour tour)
        {
            if (ModelState.IsValid)
            {
                // Cálculos automáticos
                tour.ITBIS = tour.Precio * 0.18;

                var destino = _context.Destinos
                    .Include(d => d.Pais)
                    .FirstOrDefault(d => d.DestinoId == tour.DestinoId);

                if (destino != null)
                {
                    // Duración del destino (ya guardada en la tabla Destinos)
                    tour.DuracionDias = destino.DuracionDias;
                    tour.DuracionHoras = destino.DuracionHoras;
                }

                // Fecha final = Fecha inicial + duración
                tour.FechaHoraFin = tour.Fecha.AddHours(tour.Hora.Hour)
                                              .AddMinutes(tour.Hora.Minute)
                                              .AddDays(tour.DuracionDias)
                                              .AddHours(tour.DuracionHoras);

                // Estado del tour
                tour.Estado = (tour.FechaHoraFin > DateTime.Now) ? "Vigente" : "No vigente";

                _context.Tours.Add(tour);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(tour);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var tour = _context.Tours.Find(id);
            if (tour == null) return NotFound();

            ViewBag.Paises = new SelectList(_context.Paises, "PaisId", "Nombre");
            ViewBag.Destinos = new SelectList(_context.Destinos, "DestinoId", "Nombre");

            return View(tour);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Tour tour)
        {
            if (ModelState.IsValid)
            {
                // Recalcular ITBIS
                tour.ITBIS = tour.Precio * 0.18;

                var destino = _context.Destinos
                    .Include(d => d.Pais)
                    .FirstOrDefault(d => d.DestinoId == tour.DestinoId);

                if (destino != null)
                {
                    tour.DuracionDias = destino.DuracionDias;
                    tour.DuracionHoras = destino.DuracionHoras;
                }

                // Recalcular fecha final
                tour.FechaHoraFin = tour.Fecha.AddHours(tour.Hora.Hour)
                                              .AddMinutes(tour.Hora.Minute)
                                              .AddDays(tour.DuracionDias)
                                              .AddHours(tour.DuracionHoras);

                tour.Estado = (tour.FechaHoraFin > DateTime.Now) ? "Vigente" : "No vigente";

                _context.Tours.Update(tour);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(tour);
        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            var tour = _context.Tours
                .Include(t => t.Pais)
                .Include(t => t.Destino)
                .FirstOrDefault(t => t.TourId == id);

            if (tour == null) return NotFound();

            return View(tour);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var tour = _context.Tours.Find(id);

            if (tour == null) return NotFound();

            _context.Tours.Remove(tour);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}

