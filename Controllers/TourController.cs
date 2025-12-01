using Agencias_de_tour.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Agencias_de_tour.Controllers
{
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        // constructor con inyección de IWebHostEnvironment
        public TourController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // el get de tour (Método principal para listar tours)
        public async Task<IActionResult> Index()
        {
            // necesitamos incluir país y destino para que se muestren los nombres en la vista
            var tours = _context.Tours
                .Include(t => t.Pais)
                .Include(t => t.Destino);

            return View(await tours.ToListAsync());
        }

        // función de ayuda para la subida de archivos, tambien GPT me ayudo aqui con la subida de archivo
        private async Task<string?> ProcessUploadedFile(IFormFile file)
        {
            if (file != null)
            {
                // definir la carpeta: wwwroot/images/tours/
                string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "images", "tours");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // crear nombre de archivo único
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // retornar la ruta relativa para guardar en la DB
                return "/images/tours/" + uniqueFileName;
            }
            return null;
        }

        private void LoadDropdowns()
        {
            ViewBag.Paises = new SelectList(_context.Paises, "PaisId", "Nombre");
            ViewBag.Destinos = new SelectList(_context.Destinos, "DestinoId", "Nombre");
        }

        // el get de detalles
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tour = await _context.Tours
                .Include(t => t.Pais)
                .Include(t => t.Destino)
                .FirstOrDefaultAsync(m => m.TourId == id);

            if (tour == null) return NotFound();

            return View(tour);
        }

        // el get de crear
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // el post de crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tour tour)
        {
            ModelState.Remove("Pais");
            ModelState.Remove("Destino");
            ModelState.Remove("Estado");
            ModelState.Remove("ImagenUrl");

            // 1. procesar imagen
            if (tour.ImagenFile != null)
            {
                tour.ImagenUrl = await ProcessUploadedFile(tour.ImagenFile);
            }

            // 2. logica del negocio valores por defecto, taambien GPT me ayudo con la logica del negocio
            tour.ITBIS = tour.Precio * 0.18m;
            tour.FechaHoraFin = tour.Fecha.AddDays(tour.DuracionDias).Add(tour.Hora);
            tour.Estado = "Vigente";

            if (ModelState.IsValid)
            {
                _context.Tours.Add(tour);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns();
            return View(tour);
        }

        // el get de editar
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tour = await _context.Tours.FindAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            // cargar los dropdowns país y destino
            LoadDropdowns();

            return View(tour);
        }

        // el post de editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tour tour)
        {
            if (id != tour.TourId) return NotFound();

            // eliminar claves del ModelState que dan problemas relaciones, ImagenUrl
            ModelState.Remove("Pais");
            ModelState.Remove("Destino");
            ModelState.Remove("ImagenUrl");

            // procesar imagen si se sube un nuevo archivo
            if (tour.ImagenFile != null)
            {
                // guardar la nueva imagen y obtener la URL
                string? newUrl = await ProcessUploadedFile(tour.ImagenFile);
                tour.ImagenUrl = newUrl;
            }
            // si no se subió una nueva imagen, conservamos la URL anterior
            else
            {
                // esto es necesario para conservar la URL que ya existía en la DB
                var existingTour = await _context.Tours.AsNoTracking().FirstOrDefaultAsync(t => t.TourId == id);
                tour.ImagenUrl = existingTour?.ImagenUrl;
            }

            // aqui se recalcular ITBIS y fecha fin, pdts GPT me dio el codigo, ya que no sabia como hacerlo.
            tour.ITBIS = tour.Precio * 0.18m;
            tour.FechaHoraFin = tour.Fecha.AddDays(tour.DuracionDias).Add(tour.Hora);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tour);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tours.Any(e => e.TourId == tour.TourId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns();
            return View(tour);
        }

        // el get de delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // buscamos el tour, incluyendo la información de país y destino para mostrarla
            var tour = await _context.Tours
                .Include(t => t.Pais)
                .Include(t => t.Destino)
                .FirstOrDefaultAsync(m => m.TourId == id);

            if (tour == null)
            {
                return NotFound();
            }

            return View(tour);
        }

        // el post de delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour != null)
            {
                _context.Tours.Remove(tour);
                await _context.SaveChangesAsync();
            }

            // esto te envia al listado de tours
            return RedirectToAction(nameof(Index));
        }

        
    }
}