using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class DetallesTicketController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DetallesTicketController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.DetallesTicket.Include(d => d.Ticket).Include(d => d.Usuario);
            return View(await lista.OrderByDescending(d => d.FechaDetalle).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var detalle = await _context.DetallesTicket.Include(d => d.Ticket).Include(d => d.Usuario).FirstOrDefaultAsync(m => m.DetalleId == id);
            if (detalle == null) return NotFound();
            return View(detalle);
        }

        public IActionResult Create()
        {
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket");
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleId,TicketId,Comentario,UsuarioId,EstadoAnterior,EstadoNuevo,VisibleCliente")] DetalleTicket detalle)
        {
            if (ModelState.IsValid)
            {
                detalle.FechaDetalle = DateTime.Now;
                detalle.DireccionIP = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "N/D";
                _context.Add(detalle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", detalle.TicketId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", detalle.UsuarioId);
            return View(detalle);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var detalle = await _context.DetallesTicket.FindAsync(id);
            if (detalle == null) return NotFound();
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", detalle.TicketId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", detalle.UsuarioId);
            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleId,TicketId,FechaDetalle,Comentario,UsuarioId,EstadoAnterior,EstadoNuevo,VisibleCliente,DireccionIP")] DetalleTicket detalle)
        {
            if (id != detalle.DetalleId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalle);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleExists(detalle.DetalleId)) return NotFound();
                    else throw;
                }
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", detalle.TicketId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "UsuarioId", "NombreUsuario", detalle.UsuarioId);
            return View(detalle);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var detalle = await _context.DetallesTicket.Include(d => d.Ticket).Include(d => d.Usuario).FirstOrDefaultAsync(m => m.DetalleId == id);
            if (detalle == null) return NotFound();
            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalle = await _context.DetallesTicket.FindAsync(id);
            if (detalle != null) _context.DetallesTicket.Remove(detalle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleExists(int id) => _context.DetallesTicket.Any(e => e.DetalleId == id);
    }
}
