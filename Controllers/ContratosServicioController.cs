using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class ContratosServicioController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ContratosServicioController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ContratosServicio.Include(c => c.Cliente).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contrato = await _context.ContratosServicio.Include(c => c.Cliente).FirstOrDefaultAsync(m => m.ContratoId == id);
            if (contrato == null) return NotFound();
            return View(contrato);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContratoId,ClienteId,NumeroContrato,FechaInicio,FechaFin,MontoMensual,TipoContrato,Estado,Observaciones")] ContratoServicio contrato)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(contrato);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe un contrato con ese número.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contrato.ClienteId);
            return View(contrato);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var contrato = await _context.ContratosServicio.FindAsync(id);
            if (contrato == null) return NotFound();
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contrato.ClienteId);
            return View(contrato);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContratoId,ClienteId,NumeroContrato,FechaInicio,FechaFin,MontoMensual,TipoContrato,Estado,Observaciones")] ContratoServicio contrato)
        {
            if (id != contrato.ContratoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contrato);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContratoExists(contrato.ContratoId)) return NotFound();
                    else throw;
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe otro contrato con ese número.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contrato.ClienteId);
            return View(contrato);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var contrato = await _context.ContratosServicio.Include(c => c.Cliente).FirstOrDefaultAsync(m => m.ContratoId == id);
            if (contrato == null) return NotFound();
            return View(contrato);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contrato = await _context.ContratosServicio.FindAsync(id);
            if (contrato != null)
            {
                try
                {
                    _context.ContratosServicio.Remove(contrato);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorEliminar"] = "No se puede eliminar este contrato porque tiene SLA asociados.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ContratoExists(int id) => _context.ContratosServicio.Any(e => e.ContratoId == id);
    }
}
