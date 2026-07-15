using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class AsignacionesTicketController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AsignacionesTicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AsignacionesTicket
        public async Task<IActionResult> Index()
        {
            var lista = _context.AsignacionesTicket.Include(a => a.Ticket).Include(a => a.Tecnico);
            return View(await lista.ToListAsync());
        }

        // GET: AsignacionesTicket/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var asignacion = await _context.AsignacionesTicket
                .Include(a => a.Ticket)
                .Include(a => a.Tecnico)
                .FirstOrDefaultAsync(m => m.AsignacionId == id);
            if (asignacion == null) return NotFound();

            return View(asignacion);
        }

        // GET: AsignacionesTicket/Create
        public IActionResult Create()
        {
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket");
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres");
            return View();
        }

        // POST: AsignacionesTicket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AsignacionId,TicketId,TecnicoId,Estado,Observaciones")] AsignacionTicket asignacionTicket)
        {
            if (ModelState.IsValid)
            {
                asignacionTicket.FechaAsignacion = DateTime.Now;
                _context.Add(asignacionTicket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", asignacionTicket.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", asignacionTicket.TecnicoId);
            return View(asignacionTicket);
        }

        // GET: AsignacionesTicket/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asignacionTicket = await _context.AsignacionesTicket.FindAsync(id);
            if (asignacionTicket == null) return NotFound();

            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", asignacionTicket.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", asignacionTicket.TecnicoId);
            return View(asignacionTicket);
        }

        // POST: AsignacionesTicket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AsignacionId,TicketId,TecnicoId,FechaAsignacion,FechaAceptacion,FechaCierre,Estado,Observaciones")] AsignacionTicket asignacionTicket)
        {
            if (id != asignacionTicket.AsignacionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asignacionTicket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AsignacionTicketExists(asignacionTicket.AsignacionId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", asignacionTicket.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", asignacionTicket.TecnicoId);
            return View(asignacionTicket);
        }

        // GET: AsignacionesTicket/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var asignacionTicket = await _context.AsignacionesTicket
                .Include(a => a.Ticket)
                .Include(a => a.Tecnico)
                .FirstOrDefaultAsync(m => m.AsignacionId == id);
            if (asignacionTicket == null) return NotFound();

            return View(asignacionTicket);
        }

        // POST: AsignacionesTicket/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asignacionTicket = await _context.AsignacionesTicket.FindAsync(id);
            if (asignacionTicket != null) _context.AsignacionesTicket.Remove(asignacionTicket);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AsignacionTicketExists(int id)
        {
            return _context.AsignacionesTicket.Any(e => e.AsignacionId == id);
        }
    }
}
