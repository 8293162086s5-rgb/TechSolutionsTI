using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class SucursalesClienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SucursalesClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SucursalesCliente
        public async Task<IActionResult> Index()
        {
            var lista = _context.SucursalesCliente.Include(s => s.Cliente);
            return View(await lista.ToListAsync());
        }

        // GET: SucursalesCliente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sucursal = await _context.SucursalesCliente
                .Include(s => s.Cliente)
                .FirstOrDefaultAsync(m => m.SucursalId == id);
            if (sucursal == null) return NotFound();

            return View(sucursal);
        }

        // GET: SucursalesCliente/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            return View();
        }

        // POST: SucursalesCliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SucursalId,ClienteId,CodigoSucursal,NombreSucursal,Provincia,Municipio,Direccion,Telefono,Estado")] SucursalCliente sucursalCliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sucursalCliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", sucursalCliente.ClienteId);
            return View(sucursalCliente);
        }

        // GET: SucursalesCliente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sucursalCliente = await _context.SucursalesCliente.FindAsync(id);
            if (sucursalCliente == null) return NotFound();

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", sucursalCliente.ClienteId);
            return View(sucursalCliente);
        }

        // POST: SucursalesCliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SucursalId,ClienteId,CodigoSucursal,NombreSucursal,Provincia,Municipio,Direccion,Telefono,Estado")] SucursalCliente sucursalCliente)
        {
            if (id != sucursalCliente.SucursalId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sucursalCliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SucursalClienteExists(sucursalCliente.SucursalId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", sucursalCliente.ClienteId);
            return View(sucursalCliente);
        }

        // GET: SucursalesCliente/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sucursalCliente = await _context.SucursalesCliente
                .Include(s => s.Cliente)
                .FirstOrDefaultAsync(m => m.SucursalId == id);
            if (sucursalCliente == null) return NotFound();

            return View(sucursalCliente);
        }

        // POST: SucursalesCliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sucursalCliente = await _context.SucursalesCliente.FindAsync(id);
            if (sucursalCliente != null) _context.SucursalesCliente.Remove(sucursalCliente);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SucursalClienteExists(int id)
        {
            return _context.SucursalesCliente.Any(e => e.SucursalId == id);
        }
    }
}
