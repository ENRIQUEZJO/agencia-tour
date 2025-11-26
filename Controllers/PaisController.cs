using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using System.Linq;


public class PaisController : Controller
{
    private readonly ApplicationDbContext _context;


    public PaisController(ApplicationDbContext context)
    {
        _context = context;
    }


    public IActionResult Index()
    {
        return View(_context.Paises.ToList());
    }


    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    public IActionResult Create(Pais pais)
    {
        if (!ModelState.IsValid) return View(pais);


        _context.Paises.Add(pais);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }


    public IActionResult Edit(int id)
    {
        var pais = _context.Paises.Find(id);
        if (pais == null) return NotFound();
        return View(pais);
    }


    [HttpPost]
    public IActionResult Edit(Pais pais)
    {
        if (!ModelState.IsValid) return View(pais);
        _context.Paises.Update(pais);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }


    public IActionResult Delete(int id)
    {
        var pais = _context.Paises.Find(id);
        if (pais == null) return NotFound();
        return View(pais);
    }


    [HttpPost]
    public IActionResult DeleteConfirmed(int PaisId)
    {
        var pais = _context.Paises.Find(PaisId);
        if (pais == null) return NotFound();
        _context.Paises.Remove(pais);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}