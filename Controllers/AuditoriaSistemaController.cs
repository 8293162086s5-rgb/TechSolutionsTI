using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AuditoriaSistemaController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AuditoriaSistemaController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.AuditoriasSistema.Include(a => a.Usuario);
            return View(await lista.OrderByDescending(a => a.FechaHora).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var auditoria = await _context.AuditoriasSistema.Include(a => a.Usuario).FirstOrDefaultAsync(m => m.AuditoriaId == id);
            if (auditoria == null) return NotFound();
            return View(auditoria);
        }

        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AuditoriaId,UsuarioId,TablaAfectada,RegistroId,AccionRealizada,ValoresAnteriores,ValoresNuevos,DireccionIP")] AuditoriaSistema auditoria)
        {
            if (ModelState.IsValid)
            {
                auditoria.FechaHora = DateTime.Now;
                _context.Add(auditoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", auditoria.UsuarioId);
            return View(auditoria);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var auditoria = await _context.AuditoriasSistema.FindAsync(id);
            if (auditoria == null) return NotFound();
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", auditoria.UsuarioId);
            return View(auditoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AuditoriaId,UsuarioId,TablaAfectada,RegistroId,AccionRealizada,ValoresAnteriores,ValoresNuevos,FechaHora,DireccionIP")] AuditoriaSistema auditoria)
        {
            if (id != auditoria.AuditoriaId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(auditoria);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AuditoriaExists(auditoria.AuditoriaId)) return NotFound();
                    else throw;
                }
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", auditoria.UsuarioId);
            return View(auditoria);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var auditoria = await _context.AuditoriasSistema.Include(a => a.Usuario).FirstOrDefaultAsync(m => m.AuditoriaId == id);
            if (auditoria == null) return NotFound();
            return View(auditoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var auditoria = await _context.AuditoriasSistema.FindAsync(id);
            if (auditoria != null) _context.AuditoriasSistema.Remove(auditoria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AuditoriaExists(int id) => _context.AuditoriasSistema.Any(e => e.AuditoriaId == id);
    }
}
