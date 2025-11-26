using Microsoft.AspNetCore.Mvc;
using Agencias_de_tour.Models;
using Microsoft.AspNetCore.Mvc.Rendering;





{
    ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre", destino.PaisId);
    return View(destino);
}


_context.Destinos.Add(destino);
_context.SaveChanges();
return RedirectToAction(nameof(Index));
}


public IActionResult Edit(int id)
{
    var destino = _context.Destinos.Find(id);
    if (destino == null) return NotFound();


    ViewBag.Paises = new SelectList(_context.Paises.ToList(), "PaisId", "Nombre", destino.PaisId);
    return View(destino);
}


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


public IActionResult Delete(int id)
{
    var destino = _context.Destinos.Include(d => d.Pais).FirstOrDefault(d => d.DestinoId == id);
    if (destino == null) return NotFound();
    return View(destino);
}


[HttpPost]
public IActionResult DeleteConfirmed(int DestinoId)
{
    var destino = _context.Destinos.Find(DestinoId);
    if (destino == null) return NotFound();
    _context.Destinos.Remove(destino);
    _context.SaveChanges();
    return RedirectToAction(nameof(Index));
}
}