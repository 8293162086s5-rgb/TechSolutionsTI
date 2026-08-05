using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class MantenimientosCorrectivosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MantenimientosCorrectivosController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var lista = _context.MantenimientosCorrectivos.Include(m => m.Activo).Include(m => m.Ticket).Include(m => m.Tecnico);
            return View(await lista.OrderByDescending(m => m.FechaInicio).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosCorrectivos
                .Include(m => m.Activo).Include(m => m.Ticket).Include(m => m.Tecnico)
                .FirstOrDefaultAsync(m => m.CorrectivoId == id);
            if (mant == null) return NotFound();
            return View(mant);
        }

        public IActionResult Create()
        {
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo");
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket");
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CorrectivoId,ActivoId,TicketId,FechaFinalizacion,TecnicoId,Diagnostico,SolucionAplicada,Estado")] MantenimientoCorrectivo mant)
        {
            if (ModelState.IsValid)
            {
                mant.FechaInicio = DateTime.Now;
                _context.Add(mant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", mant.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosCorrectivos.FindAsync(id);
            if (mant == null) return NotFound();
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", mant.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CorrectivoId,ActivoId,TicketId,FechaInicio,FechaFinalizacion,TecnicoId,Diagnostico,SolucionAplicada,Estado")] MantenimientoCorrectivo mant)
        {
            if (id != mant.CorrectivoId) return NotFound();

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
                    if (!MantExists(mant.CorrectivoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["ActivoId"] = new SelectList(_context.ActivosTecnologicos, "ActivoId", "CodigoActivo", mant.ActivoId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "NumeroTicket", mant.TicketId);
            ViewData["TecnicoId"] = new SelectList(_context.Tecnicos, "TecnicoId", "Nombres", mant.TecnicoId);
            return View(mant);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var mant = await _context.MantenimientosCorrectivos
                .Include(m => m.Activo).Include(m => m.Ticket).Include(m => m.Tecnico)
                .FirstOrDefaultAsync(m => m.CorrectivoId == id);
            if (mant == null) return NotFound();
            return View(mant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mant = await _context.MantenimientosCorrectivos.FindAsync(id);
            if (mant != null) _context.MantenimientosCorrectivos.Remove(mant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MantExists(int id) => _context.MantenimientosCorrectivos.Any(e => e.CorrectivoId == id);
    }
}
