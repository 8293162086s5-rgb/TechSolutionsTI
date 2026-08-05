using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class RepuestosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RepuestosController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Repuestos.Include(r => r.Inventario).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var repuesto = await _context.Repuestos.Include(r => r.Inventario).FirstOrDefaultAsync(m => m.RepuestoId == id);
            if (repuesto == null) return NotFound();
            return View(repuesto);
        }

        public IActionResult Create()
        {
            ViewData["InventarioId"] = new SelectList(_context.Inventarios, "InventarioId", "NombreArticulo");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RepuestoId,InventarioId,NombreRepuesto,Marca,ModeloCompatible,NumeroParte,PrecioCosto,Estado,Observaciones")] Repuesto repuesto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(repuesto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InventarioId"] = new SelectList(_context.Inventarios, "InventarioId", "NombreArticulo", repuesto.InventarioId);
            return View(repuesto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var repuesto = await _context.Repuestos.FindAsync(id);
            if (repuesto == null) return NotFound();
            ViewData["InventarioId"] = new SelectList(_context.Inventarios, "InventarioId", "NombreArticulo", repuesto.InventarioId);
            return View(repuesto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RepuestoId,InventarioId,NombreRepuesto,Marca,ModeloCompatible,NumeroParte,PrecioCosto,Estado,Observaciones")] Repuesto repuesto)
        {
            if (id != repuesto.RepuestoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(repuesto);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RepuestoExists(repuesto.RepuestoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["InventarioId"] = new SelectList(_context.Inventarios, "InventarioId", "NombreArticulo", repuesto.InventarioId);
            return View(repuesto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var repuesto = await _context.Repuestos.Include(r => r.Inventario).FirstOrDefaultAsync(m => m.RepuestoId == id);
            if (repuesto == null) return NotFound();
            return View(repuesto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var repuesto = await _context.Repuestos.FindAsync(id);
            if (repuesto != null)
            {
                try
                {
                    _context.Repuestos.Remove(repuesto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorEliminar"] = "No se puede eliminar este repuesto porque tiene usos registrados.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RepuestoExists(int id) => _context.Repuestos.Any(e => e.RepuestoId == id);
    }
}
