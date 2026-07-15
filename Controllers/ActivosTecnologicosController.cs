using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class ActivosTecnologicosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ActivosTecnologicosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ActivosTecnologicos
        public async Task<IActionResult> Index()
        {
            var lista = _context.ActivosTecnologicos.Include(a => a.Cliente).Include(a => a.Sucursal);
            return View(await lista.ToListAsync());
        }

        // GET: ActivosTecnologicos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var activo = await _context.ActivosTecnologicos
                .Include(a => a.Cliente)
                .Include(a => a.Sucursal)
                .FirstOrDefaultAsync(m => m.ActivoId == id);
            if (activo == null) return NotFound();

            return View(activo);
        }

        // GET: ActivosTecnologicos/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal");
            return View();
        }

        // POST: ActivosTecnologicos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ActivoId,ClienteId,SucursalId,CodigoActivo,TipoActivo,Marca,Modelo,NumeroSerie,Estado")] ActivoTecnologico activoTecnologico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(activoTecnologico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", activoTecnologico.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", activoTecnologico.SucursalId);
            return View(activoTecnologico);
        }

        // GET: ActivosTecnologicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var activoTecnologico = await _context.ActivosTecnologicos.FindAsync(id);
            if (activoTecnologico == null) return NotFound();

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", activoTecnologico.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", activoTecnologico.SucursalId);
            return View(activoTecnologico);
        }

        // POST: ActivosTecnologicos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ActivoId,ClienteId,SucursalId,CodigoActivo,TipoActivo,Marca,Modelo,NumeroSerie,Estado")] ActivoTecnologico activoTecnologico)
        {
            if (id != activoTecnologico.ActivoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(activoTecnologico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActivoTecnologicoExists(activoTecnologico.ActivoId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", activoTecnologico.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", activoTecnologico.SucursalId);
            return View(activoTecnologico);
        }

        // GET: ActivosTecnologicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var activoTecnologico = await _context.ActivosTecnologicos
                .Include(a => a.Cliente)
                .Include(a => a.Sucursal)
                .FirstOrDefaultAsync(m => m.ActivoId == id);
            if (activoTecnologico == null) return NotFound();

            return View(activoTecnologico);
        }

        // POST: ActivosTecnologicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var activoTecnologico = await _context.ActivosTecnologicos.FindAsync(id);
            if (activoTecnologico != null) _context.ActivosTecnologicos.Remove(activoTecnologico);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ActivoTecnologicoExists(int id)
        {
            return _context.ActivosTecnologicos.Any(e => e.ActivoId == id);
        }
    }
}
