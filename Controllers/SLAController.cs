using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class SLAController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SLAController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.AcuerdosSLA.Include(s => s.Contrato).ThenInclude(c => c!.Cliente).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var sla = await _context.AcuerdosSLA.Include(s => s.Contrato).ThenInclude(c => c!.Cliente).FirstOrDefaultAsync(m => m.SLAId == id);
            if (sla == null) return NotFound();
            return View(sla);
        }

        public IActionResult Create()
        {
            ViewData["ContratoId"] = new SelectList(_context.ContratosServicio, "ContratoId", "NumeroContrato");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SLAId,ContratoId,NombreSLA,TiempoRespuesta,TiempoResolucion,NivelCriticidad,Penalidad,Estado,Observaciones")] SLA sla)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sla);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContratoId"] = new SelectList(_context.ContratosServicio, "ContratoId", "NumeroContrato", sla.ContratoId);
            return View(sla);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var sla = await _context.AcuerdosSLA.FindAsync(id);
            if (sla == null) return NotFound();
            ViewData["ContratoId"] = new SelectList(_context.ContratosServicio, "ContratoId", "NumeroContrato", sla.ContratoId);
            return View(sla);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SLAId,ContratoId,NombreSLA,TiempoRespuesta,TiempoResolucion,NivelCriticidad,Penalidad,Estado,Observaciones")] SLA sla)
        {
            if (id != sla.SLAId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sla);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SLAExists(sla.SLAId)) return NotFound();
                    else throw;
                }
            }
            ViewData["ContratoId"] = new SelectList(_context.ContratosServicio, "ContratoId", "NumeroContrato", sla.ContratoId);
            return View(sla);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var sla = await _context.AcuerdosSLA.Include(s => s.Contrato).FirstOrDefaultAsync(m => m.SLAId == id);
            if (sla == null) return NotFound();
            return View(sla);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sla = await _context.AcuerdosSLA.FindAsync(id);
            if (sla != null) _context.AcuerdosSLA.Remove(sla);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SLAExists(int id) => _context.AcuerdosSLA.Any(e => e.SLAId == id);
    }
}
