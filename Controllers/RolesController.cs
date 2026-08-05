using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Roles.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.Roles.FirstOrDefaultAsync(m => m.RolId == id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RolId,NombreRol,Descripcion,NivelAcceso,PuedeCrear,PuedeModificar,PuedeEliminar,PuedeConsultar")] Rol rol)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(rol);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe un rol con ese nombre.");
                }
            }
            return View(rol);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.Roles.FindAsync(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RolId,NombreRol,Descripcion,NivelAcceso,PuedeCrear,PuedeModificar,PuedeEliminar,PuedeConsultar")] Rol rol)
        {
            if (id != rol.RolId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rol);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RolExists(rol.RolId)) return NotFound();
                    else throw;
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe otro rol con ese nombre.");
                }
            }
            return View(rol);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.Roles.FirstOrDefaultAsync(m => m.RolId == id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol != null)
            {
                try
                {
                    _context.Roles.Remove(rol);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorEliminar"] = "No se puede eliminar este rol porque tiene usuarios asignados.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RolExists(int id) => _context.Roles.Any(e => e.RolId == id);
    }
}
