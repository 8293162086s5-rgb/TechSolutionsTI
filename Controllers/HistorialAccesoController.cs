using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HistorialAccesoController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HistorialAccesoController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.HistorialesAcceso.Include(h => h.Usuario);
            return View(await lista.OrderByDescending(h => h.FechaHoraIngreso).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var historial = await _context.HistorialesAcceso.Include(h => h.Usuario).FirstOrDefaultAsync(m => m.HistorialId == id);
            if (historial == null) return NotFound();
            return View(historial);
        }

        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HistorialId,UsuarioId,DireccionIP,Navegador,SistemaOperativo,Exitoso,Ubicacion")] HistorialAcceso historial)
        {
            if (ModelState.IsValid)
            {
                historial.FechaHoraIngreso = DateTime.Now;
                _context.Add(historial);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", historial.UsuarioId);
            return View(historial);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var historial = await _context.HistorialesAcceso.FindAsync(id);
            if (historial == null) return NotFound();
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", historial.UsuarioId);
            return View(historial);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HistorialId,UsuarioId,FechaHoraIngreso,FechaHoraSalida,DireccionIP,Navegador,SistemaOperativo,Exitoso,Ubicacion")] HistorialAcceso historial)
        {
            if (id != historial.HistorialId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historial);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistorialExists(historial.HistorialId)) return NotFound();
                    else throw;
                }
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", historial.UsuarioId);
            return View(historial);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var historial = await _context.HistorialesAcceso.Include(h => h.Usuario).FirstOrDefaultAsync(m => m.HistorialId == id);
            if (historial == null) return NotFound();
            return View(historial);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historial = await _context.HistorialesAcceso.FindAsync(id);
            if (historial != null) _context.HistorialesAcceso.Remove(historial);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HistorialExists(int id) => _context.HistorialesAcceso.Any(e => e.HistorialId == id);
    }
}
