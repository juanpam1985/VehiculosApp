using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehiculosApp.Data;
using VehiculosApp.Models;

namespace VehiculosApp.Controllers;

public class MarcasController : Controller
{
    private readonly AppDbContext _context;

    public MarcasController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Marcas
            .Include(m => m.Vehiculos)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas
            .Include(m => m.Vehiculos)
            .FirstOrDefaultAsync(m => m.MarcaId == id);

        if (marca == null)
        {
            return NotFound();
        }

        return View(marca);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MarcaId,Nombre,PaisOrigen,AnioFundacion,Estado")] Marca marca)
    {
        if (ModelState.IsValid)
        {
            _context.Add(marca);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(marca);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas.FindAsync(id);
        if (marca == null)
        {
            return NotFound();
        }

        return View(marca);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MarcaId,Nombre,PaisOrigen,AnioFundacion,Estado")] Marca marca)
    {
        if (id != marca.MarcaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(marca);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MarcaExists(marca.MarcaId))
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

        return View(marca);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas
            .Include(m => m.Vehiculos)
            .FirstOrDefaultAsync(m => m.MarcaId == id);

        if (marca == null)
        {
            return NotFound();
        }

        return View(marca);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var marca = await _context.Marcas
            .Include(m => m.Vehiculos)
            .FirstOrDefaultAsync(m => m.MarcaId == id);

        if (marca == null)
        {
            return NotFound();
        }

        if (marca.Vehiculos != null && marca.Vehiculos.Any())
        {
            ModelState.AddModelError(string.Empty, "No se puede eliminar la marca porque tiene vehículos relacionados.");
            return View("Delete", marca);
        }

        _context.Marcas.Remove(marca);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MarcaExists(int id)
    {
        return _context.Marcas.Any(e => e.MarcaId == id);
    }
}
