using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class NotificacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public NotificacionesController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.Notificaciones.Include(n => n.Usuario);
            return View(await lista.OrderByDescending(n => n.FechaEnvio).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var noti = await _context.Notificaciones.Include(n => n.Usuario).FirstOrDefaultAsync(m => m.NotificacionId == id);
            if (noti == null) return NotFound();
            return View(noti);
        }

        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NotificacionId,UsuarioId,Titulo,Mensaje,TipoNotificacion,Prioridad,Estado")] Notificacion noti)
        {
            if (ModelState.IsValid)
            {
                noti.FechaEnvio = DateTime.Now;
                noti.Leida = false;
                _context.Add(noti);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", noti.UsuarioId);
            return View(noti);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var noti = await _context.Notificaciones.FindAsync(id);
            if (noti == null) return NotFound();
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", noti.UsuarioId);
            return View(noti);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NotificacionId,UsuarioId,Titulo,Mensaje,FechaEnvio,TipoNotificacion,Leida,Prioridad,Estado")] Notificacion noti)
        {
            if (id != noti.NotificacionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(noti);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NotiExists(noti.NotificacionId)) return NotFound();
                    else throw;
                }
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", noti.UsuarioId);
            return View(noti);
        }

        // POST: Notificaciones/MarcarLeida
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarLeida(int id)
        {
            var noti = await _context.Notificaciones.FindAsync(id);
            if (noti != null)
            {
                noti.Leida = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var noti = await _context.Notificaciones.Include(n => n.Usuario).FirstOrDefaultAsync(m => m.NotificacionId == id);
            if (noti == null) return NotFound();
            return View(noti);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var noti = await _context.Notificaciones.FindAsync(id);
            if (noti != null) _context.Notificaciones.Remove(noti);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NotiExists(int id) => _context.Notificaciones.Any(e => e.NotificacionId == id);
    }
}
