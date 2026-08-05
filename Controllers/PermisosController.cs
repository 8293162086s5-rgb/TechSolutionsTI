using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PermisosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PermisosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Permisos.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var permiso = await _context.Permisos.FirstOrDefaultAsync(m => m.PermisoId == id);
            if (permiso == null) return NotFound();
            return View(permiso);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PermisoId,NombrePermiso,Modulo,Accion,Descripcion,Estado")] Permiso permiso)
        {
            if (ModelState.IsValid)
            {
                permiso.FechaCreacion = DateTime.Now;
                _context.Add(permiso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(permiso);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var permiso = await _context.Permisos.FindAsync(id);
            if (permiso == null) return NotFound();
            return View(permiso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PermisoId,NombrePermiso,Modulo,Accion,Descripcion,FechaCreacion,Estado")] Permiso permiso)
        {
            if (id != permiso.PermisoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(permiso);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PermisoExists(permiso.PermisoId)) return NotFound();
                    else throw;
                }
            }
            return View(permiso);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var permiso = await _context.Permisos.FirstOrDefaultAsync(m => m.PermisoId == id);
            if (permiso == null) return NotFound();
            return View(permiso);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var permiso = await _context.Permisos.FindAsync(id);
            if (permiso != null) _context.Permisos.Remove(permiso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PermisoExists(int id) => _context.Permisos.Any(e => e.PermisoId == id);
    }
}
