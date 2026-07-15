using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tickets  (con busqueda y filtros)
        public async Task<IActionResult> Index(string? busqueda, string? estado, string? prioridad)
        {
            var query = _context.Tickets
                .Include(t => t.Cliente)
                .Include(t => t.Sucursal)
                .Include(t => t.Categoria)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(t =>
                    t.NumeroTicket.Contains(busqueda) ||
                    (t.Cliente != null && t.Cliente.NombreCliente.Contains(busqueda)) ||
                    t.Descripcion.Contains(busqueda));
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(t => t.Estado == estado);
            }

            if (!string.IsNullOrWhiteSpace(prioridad))
            {
                query = query.Where(t => t.Prioridad == prioridad);
            }

            ViewData["BusquedaActual"] = busqueda;
            ViewData["EstadoActual"] = estado;
            ViewData["PrioridadActual"] = prioridad;

            var resultado = await query.OrderByDescending(t => t.FechaCreacion).ToListAsync();
            return View(resultado);
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Cliente)
                .Include(t => t.Sucursal)
                .Include(t => t.Categoria)
                .FirstOrDefaultAsync(m => m.TicketId == id);
            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // GET: Tickets/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente");
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal");
            ViewData["CategoriaId"] = new SelectList(_context.CategoriasServicio, "CategoriaId", "NombreCategoria");
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TicketId,NumeroTicket,ClienteId,SucursalId,CategoriaId,Prioridad,Estado,Descripcion")] Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                ticket.FechaCreacion = DateTime.Now;
                try
                {
                    _context.Add(ticket);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe un ticket registrado con ese número.");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el ticket.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", ticket.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", ticket.SucursalId);
            ViewData["CategoriaId"] = new SelectList(_context.CategoriasServicio, "CategoriaId", "NombreCategoria", ticket.CategoriaId);
            return View(ticket);
        }

        // GET: Tickets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", ticket.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", ticket.SucursalId);
            ViewData["CategoriaId"] = new SelectList(_context.CategoriasServicio, "CategoriaId", "NombreCategoria", ticket.CategoriaId);
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TicketId,NumeroTicket,ClienteId,SucursalId,CategoriaId,FechaCreacion,Prioridad,Estado,Descripcion")] Ticket ticket)
        {
            if (id != ticket.TicketId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.TicketId)) return NotFound();
                    else throw;
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe otro ticket con ese número.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "NombreCliente", ticket.ClienteId);
            ViewData["SucursalId"] = new SelectList(_context.SucursalesCliente, "SucursalId", "NombreSucursal", ticket.SucursalId);
            ViewData["CategoriaId"] = new SelectList(_context.CategoriasServicio, "CategoriaId", "NombreCategoria", ticket.CategoriaId);
            return View(ticket);
        }

        // GET: Tickets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Cliente)
                .Include(t => t.Sucursal)
                .Include(t => t.Categoria)
                .FirstOrDefaultAsync(m => m.TicketId == id);
            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                try
                {
                    _context.Tickets.Remove(ticket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorEliminar"] = "No se puede eliminar este ticket porque tiene asignaciones asociadas.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.TicketId == id);
        }
    }
}
