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

        // GET: Tickets (con busqueda y filtros)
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
                .Include(t => t.ProblemasAdicionales)
                .FirstOrDefaultAsync(m => m.TicketId == id);
            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // POST: Tickets/AgregarProblema
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarProblema(int ticketId, string descripcionProblema)
        {
            if (string.IsNullOrWhiteSpace(descripcionProblema))
            {
                TempData["ErrorProblema"] = "Debe escribir una descripción para el problema adicional.";
                return RedirectToAction(nameof(Details), new { id = ticketId });
            }

            var ticketExiste = await _context.Tickets.AnyAsync(t => t.TicketId == ticketId);
            if (!ticketExiste) return NotFound();

            var nuevoProblema = new ProblemaAdicionalTicket
            {
                TicketId = ticketId,
                Descripcion = descripcionProblema.Trim(),
                FechaAgregado = DateTime.Now,
                Resuelto = false
            };

            _context.ProblemasAdicionalesTicket.Add(nuevoProblema);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Problema adicional agregado correctamente.";
            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        // POST: Tickets/EliminarProblema
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarProblema(int problemaId, int ticketId)
        {
            var problema = await _context.ProblemasAdicionalesTicket.FindAsync(problemaId);
            if (problema != null)
            {
                _context.ProblemasAdicionalesTicket.Remove(problema);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        // POST: Tickets/MarcarProblemaResuelto
        // Solo Tecnicos y Administradores pueden tachar/marcar problemas como resueltos
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Tecnico,Administrador")]
        public async Task<IActionResult> MarcarProblemaResuelto(int problemaId, int ticketId)
        {
            var problema = await _context.ProblemasAdicionalesTicket.FindAsync(problemaId);
            if (problema == null) return NotFound();

            // Alterna entre resuelto y no resuelto
            problema.Resuelto = !problema.Resuelto;
            problema.FechaResuelto = problema.Resuelto ? DateTime.Now : null;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = ticketId });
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
        public async Task<IActionResult> Create([Bind("TicketId,NumeroTicket,ClienteId,SucursalId,CategoriaId,Prioridad,Estado,Descripcion")] Ticket ticket, string[]? problemasAdicionales)
        {
            bool numeroYaExiste = await _context.Tickets.AnyAsync(t => t.NumeroTicket == ticket.NumeroTicket);
            if (numeroYaExiste)
            {
                ModelState.AddModelError(nameof(ticket.NumeroTicket), $"Ya existe un ticket registrado con el número '{ticket.NumeroTicket}'. Por favor, utilice un número diferente.");
            }

            if (ModelState.IsValid)
            {
                ticket.FechaCreacion = DateTime.Now;
                try
                {
                    _context.Add(ticket);
                    await _context.SaveChangesAsync();

                    if (problemasAdicionales != null)
                    {
                        foreach (var descripcion in problemasAdicionales)
                        {
                            if (!string.IsNullOrWhiteSpace(descripcion))
                            {
                                _context.ProblemasAdicionalesTicket.Add(new ProblemaAdicionalTicket
                                {
                                    TicketId = ticket.TicketId,
                                    Descripcion = descripcion.Trim(),
                                    FechaAgregado = DateTime.Now,
                                    Resuelto = false
                                });
                            }
                        }
                        await _context.SaveChangesAsync();
                    }

                    TempData["Mensaje"] = "El ticket se creó correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                {
                    ModelState.AddModelError(string.Empty, "Ya existe un ticket registrado con ese número.");
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el ticket. Verifique los datos ingresados.");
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

        // POST: Tickets/Edit/5 -- el numero de ticket NUNCA se modifica
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TicketId,NumeroTicket,ClienteId,SucursalId,CategoriaId,FechaCreacion,Prioridad,Estado,Descripcion")] Ticket ticket)
        {
            if (id != ticket.TicketId) return NotFound();

            var ticketOriginal = await _context.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.TicketId == id);
            if (ticketOriginal == null) return NotFound();

            ticket.NumeroTicket = ticketOriginal.NumeroTicket;
            ticket.FechaCreacion = ticketOriginal.FechaCreacion;
            ModelState.Remove(nameof(ticket.NumeroTicket));

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "El ticket se actualizó correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.TicketId)) return NotFound();
                    else throw;
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar los cambios.");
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
