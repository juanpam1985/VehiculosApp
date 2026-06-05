using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VehiculosApp.Data;
using VehiculosApp.Models;

namespace VehiculosApp.Controllers;

public class VehiculosController : Controller
{
    private readonly AppDbContext _context;

    public VehiculosController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vehiculos = _context.Vehiculos.Include(v => v.Marca);
        return View(await vehiculos.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculo = await _context.Vehiculos
            .Include(v => v.Marca)
            .FirstOrDefaultAsync(m => m.VehiculoId == id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        return View(vehiculo);
    }

    public IActionResult Create()
    {
        ViewData["MarcaId"] = new SelectList(_context.Marcas, "MarcaId", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VehiculoId,Modelo,Anio,Precio,MarcaId")] Vehiculo vehiculo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vehiculo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["MarcaId"] = new SelectList(_context.Marcas, "MarcaId", "Nombre", vehiculo.MarcaId);
        return View(vehiculo);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo == null)
        {
            return NotFound();
        }

        ViewData["MarcaId"] = new SelectList(_context.Marcas, "MarcaId", "Nombre", vehiculo.MarcaId);
        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("VehiculoId,Modelo,Anio,Precio,MarcaId")] Vehiculo vehiculo)
    {
        if (id != vehiculo.VehiculoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vehiculo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehiculoExists(vehiculo.VehiculoId))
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

        ViewData["MarcaId"] = new SelectList(_context.Marcas, "MarcaId", "Nombre", vehiculo.MarcaId);
        return View(vehiculo);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehiculo = await _context.Vehiculos
            .Include(v => v.Marca)
            .FirstOrDefaultAsync(m => m.VehiculoId == id);

        if (vehiculo == null)
        {
            return NotFound();
        }

        return View(vehiculo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo != null)
        {
            _context.Vehiculos.Remove(vehiculo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VehiculoExists(int id)
    {
        return _context.Vehiculos.Any(e => e.VehiculoId == id);
    }
}
