using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class ContactosClienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactosClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ContactosCliente.Include(c => c.Cliente).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contacto = await _context.ContactosCliente.Include(c => c.Cliente).FirstOrDefaultAsync(m => m.ContactoId == id);
            if (contacto == null) return NotFound();
            return View(contacto);
        }

        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContactoId,ClienteId,Nombres,Apellidos,Cargo,Telefono,Correo,EsPrincipal,Estado")] ContactoCliente contacto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(contacto);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar. Verifique los datos ingresados.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contacto.ClienteId);
            return View(contacto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var contacto = await _context.ContactosCliente.FindAsync(id);
            if (contacto == null) return NotFound();
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contacto.ClienteId);
            return View(contacto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContactoId,ClienteId,Nombres,Apellidos,Cargo,Telefono,Correo,EsPrincipal,Estado")] ContactoCliente contacto)
        {
            if (id != contacto.ContactoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contacto);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactoExists(contacto.ContactoId)) return NotFound();
                    else throw;
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", contacto.ClienteId);
            return View(contacto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var contacto = await _context.ContactosCliente.Include(c => c.Cliente).FirstOrDefaultAsync(m => m.ContactoId == id);
            if (contacto == null) return NotFound();
            return View(contacto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contacto = await _context.ContactosCliente.FindAsync(id);
            if (contacto != null) _context.ContactosCliente.Remove(contacto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContactoExists(int id) => _context.ContactosCliente.Any(e => e.ContactoId == id);
    }
}
