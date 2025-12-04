using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Método Index Modificado
    public async Task<IActionResult> Index()
    {
        // 1. Cargar la lista de tours
        var toursPopulares = _context.Tours
            // Incluimos País y Destino para mostrar el nombre del lugar
            .Include(t => t.Pais)
            .Include(t => t.Destino)
            // Filtramos o limitamos los tours si solo queremos los 'populares' (ej: los primeros 4)
            .OrderByDescending(t => t.Fecha)
            .Take(4); // Limitar a 4 tours para la sección "Tours Más Populares"

        // 2. Pasamos la lista a la vista. 
        // ¡La propiedad ImagenUrl es cargada automáticamente porque está en el modelo Tour!
        return View(await toursPopulares.ToListAsync());
    }

    

    public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
}

