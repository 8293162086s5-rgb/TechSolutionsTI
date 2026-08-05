using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Data;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                TotalClientes = await _context.Clientes.CountAsync(),
                TotalTickets = await _context.Tickets.CountAsync(),
                TicketsAbiertos = await _context.Tickets.CountAsync(t => t.Estado == "Abierto"),
                TicketsEnProceso = await _context.Tickets.CountAsync(t => t.Estado == "En Proceso"),
                TicketsCerrados = await _context.Tickets.CountAsync(t => t.Estado == "Cerrado"),
                TotalTecnicos = await _context.Tecnicos.CountAsync(),
                TotalActivos = await _context.ActivosTecnologicos.CountAsync(),

                TicketsPorPrioridad = await _context.Tickets
                    .GroupBy(t => t.Prioridad)
                    .Select(g => new EstadisticaItem { Etiqueta = g.Key, Cantidad = g.Count() })
                    .ToListAsync(),

                TicketsPorCategoria = await _context.Tickets
                    .Include(t => t.Categoria)
                    .GroupBy(t => t.Categoria!.NombreCategoria)
                    .Select(g => new EstadisticaItem { Etiqueta = g.Key ?? "Sin categoría", Cantidad = g.Count() })
                    .ToListAsync(),

                TicketsPorTecnico = await _context.AsignacionesTicket
                    .Include(a => a.Tecnico)
                    .GroupBy(a => a.Tecnico!.Nombres + " " + a.Tecnico!.Apellidos)
                    .Select(g => new EstadisticaItem { Etiqueta = g.Key ?? "Sin asignar", Cantidad = g.Count() })
                    .ToListAsync(),

                TicketsRecientes = await _context.Tickets
                    .Include(t => t.Cliente)
                    .Include(t => t.Categoria)
                    .OrderByDescending(t => t.FechaCreacion)
                    .Take(5)
                    .ToListAsync(),

                // ===== Nuevas estadisticas =====
                ArticulosStockBajo = await _context.Inventarios
                    .Where(i => i.CantidadDisponible <= i.StockMinimo)
                    .CountAsync(),

                ContratosPorVencer = await _context.ContratosServicio
                    .Where(c => c.Estado == "Activo" && c.FechaFin <= DateTime.Now.AddDays(30))
                    .CountAsync(),

                NotificacionesNoLeidas = await _context.Notificaciones
                    .Where(n => !n.Leida)
                    .CountAsync(),

                MantenimientosPendientes = await _context.MantenimientosPreventivos
                    .Where(m => m.Estado == "Programado")
                    .CountAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
