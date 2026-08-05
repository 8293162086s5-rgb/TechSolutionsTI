using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class MantenimientosPreventivosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MantenimientosPreventivosController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.MantenimientosPreventivos.Include(m => m.Activo).Include(m => m.Tecnico);
            return View(await lista.OrderByDescending(m => m.FechaProgramada).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosPreventivos.Include(m => m.Activo).Include(m => m.Tecnico).FirstOrDefaultAsync(m => m.PreventivoId == id);
            if (mant == null) return NotFound();
            return View(mant);
        }

        public IActionResult Create()
        {
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo");
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PreventivoId,ActivoId,FechaProgramada,FechaRealizada,TecnicoId,Estado,Resultado,Observaciones")] MantenimientoPreventivo mant)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosPreventivos.FindAsync(id);
            if (mant == null) return NotFound();
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PreventivoId,ActivoId,FechaProgramada,FechaRealizada,TecnicoId,Estado,Resultado,Observaciones")] MantenimientoPreventivo mant)
        {
            if (id != mant.PreventivoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mant);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MantExists(mant.PreventivoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosPreventivos.Include(m => m.Activo).Include(m => m.Tecnico).FirstOrDefaultAsync(m => m.PreventivoId == id);
            if (mant == null) return NotFound();
            return View(mant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mant = await _context.MantenimientosPreventivos.FindAsync(id);
            if (mant != null) _context.MantenimientosPreventivos.Remove(mant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MantExists(int id) => _context.MantenimientosPreventivos.Any(e => e.PreventivoId == id);
    }
}
