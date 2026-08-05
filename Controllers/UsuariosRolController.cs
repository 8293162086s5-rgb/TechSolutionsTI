using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosRolController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosRolController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lista = _context.UsuariosRol.Include(ur => ur.Usuario).Include(ur => ur.Rol);
            return View(await lista.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var usuarioRol = await _context.UsuariosRol
                .Include(ur => ur.Usuario).Include(ur => ur.Rol).Include(ur => ur.UsuarioQueAsigno)
                .FirstOrDefaultAsync(m => m.UsuarioRolId == id);
            if (usuarioRol == null) return NotFound();
            return View(usuarioRol);
        }

        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            ViewData["RolId"] = new SelectList(_context.Roles, "RolId", "NombreRol");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsuarioRolId,UsuarioId,RolId,Estado,Observacion")] UsuarioRol usuarioRol)
        {
            if (ModelState.IsValid)
            {
                usuarioRol.FechaAsignacion = DateTime.Now;

                // Registra quien hizo la asignacion, usando el usuario logueado actualmente
                var usuarioIdClaim = User.FindFirst("UsuarioId")?.Value;
                if (int.TryParse(usuarioIdClaim, out int idAdministrador))
                {
                    usuarioRol.AsignadoPor = idAdministrador;
                }

                _context.Add(usuarioRol);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", usuarioRol.UsuarioId);
            ViewData["RolId"] = new SelectList(_context.Roles, "RolId", "NombreRol", usuarioRol.RolId);
            return View(usuarioRol);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuarioRol = await _context.UsuariosRol.FindAsync(id);
            if (usuarioRol == null) return NotFound();
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", usuarioRol.UsuarioId);
            ViewData["RolId"] = new SelectList(_context.Roles, "RolId", "NombreRol", usuarioRol.RolId);
            return View(usuarioRol);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UsuarioRolId,UsuarioId,RolId,FechaAsignacion,AsignadoPor,Estado,Observacion")] UsuarioRol usuarioRol)
        {
            if (id != usuarioRol.UsuarioRolId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuarioRol);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioRolExists(usuarioRol.UsuarioRolId)) return NotFound();
                    else throw;
                }
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", usuarioRol.UsuarioId);
            ViewData["RolId"] = new SelectList(_context.Roles, "RolId", "NombreRol", usuarioRol.RolId);
            return View(usuarioRol);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var usuarioRol = await _context.UsuariosRol
                .Include(ur => ur.Usuario).Include(ur => ur.Rol)
                .FirstOrDefaultAsync(m => m.UsuarioRolId == id);
            if (usuarioRol == null) return NotFound();
            return View(usuarioRol);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioRol = await _context.UsuariosRol.FindAsync(id);
            if (usuarioRol != null) _context.UsuariosRol.Remove(usuarioRol);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioRolExists(int id) => _context.UsuariosRol.Any(e => e.UsuarioRolId == id);
    }
}
