using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class UsosRepuestoController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UsosRepuestoController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.UsosRepuesto.Include(u => u.Ticket).Include(u => u.Repuesto).Include(u => u.Tecnico);
            return View(await lista.OrderByDescending(u => u.FechaUso).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var uso = await _context.UsosRepuesto
                .Include(u => u.Ticket).Include(u => u.Repuesto).Include(u => u.Tecnico)
                .FirstOrDefaultAsync(m => m.UsoRepuestoId == id);
            if (uso == null) return NotFound();
            return View(uso);
        }

        public IActionResult Create()
        {
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket");
            ViewData["RepuestoId"] = new SelectList(_context.Repuestos, "RepuestoId", "NombreRepuesto");
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsoRepuestoId,TicketId,RepuestoId,CantidadUtilizada,TecnicoId,CostoTotal,Observaciones,Estado")] UsoRepuesto uso)
        {
            if (ModelState.IsValid)
            {
                uso.FechaUso = DateTime.Now;
                _context.Add(uso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", uso.TicketId);
            ViewData["RepuestoId"] = new SelectList(_context.Repuestos, "RepuestoId", "NombreRepuesto", uso.RepuestoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", uso.TecnicoId);
            return View(uso);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var uso = await _context.UsosRepuesto.FindAsync(id);
            if (uso == null) return NotFound();
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", uso.TicketId);
            ViewData["RepuestoId"] = new SelectList(_context.Repuestos, "RepuestoId", "NombreRepuesto", uso.RepuestoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", uso.TecnicoId);
            return View(uso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UsoRepuestoId,TicketId,RepuestoId,CantidadUtilizada,FechaUso,TecnicoId,CostoTotal,Observaciones,Estado")] UsoRepuesto uso)
        {
            if (id != uso.UsoRepuestoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(uso);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsoExists(uso.UsoRepuestoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", uso.TicketId);
            ViewData["RepuestoId"] = new SelectList(_context.Repuestos, "RepuestoId", "NombreRepuesto", uso.RepuestoId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", uso.TecnicoId);
            return View(uso);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var uso = await _context.UsosRepuesto
                .Include(u => u.Ticket).Include(u => u.Repuesto).Include(u => u.Tecnico)
                .FirstOrDefaultAsync(m => m.UsoRepuestoId == id);
            if (uso == null) return NotFound();
            return View(uso);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uso = await _context.UsosRepuesto.FindAsync(id);
            if (uso != null) _context.UsosRepuesto.Remove(uso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsoExists(int id) => _context.UsosRepuesto.Any(e => e.UsoRepuestoId == id);
    }
}
