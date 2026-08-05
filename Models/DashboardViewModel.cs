namespace TechSolutionsTI.Models
{
    public class DashboardViewModel
    {
        public int TotalClientes { get; set; }
        public int TotalTickets { get; set; }
        public int TicketsAbiertos { get; set; }
        public int TicketsEnProceso { get; set; }
        public int TicketsCerrados { get; set; }
        public int TotalTecnicos { get; set; }
        public int TotalActivos { get; set; }

        public List<EstadisticaItem> TicketsPorPrioridad { get; set; } = new();
        public List<EstadisticaItem> TicketsPorCategoria { get; set; } = new();
        public List<EstadisticaItem> TicketsPorTecnico { get; set; } = new();

        public List<Ticket> TicketsRecientes { get; set; } = new();

        // ===== Nuevas estadisticas =====
        public int ArticulosStockBajo { get; set; }
        public int ContratosPorVencer { get; set; }
        public int NotificacionesNoLeidas { get; set; }
        public int MantenimientosPendientes { get; set; }
    }

    public class EstadisticaItem
    {
        public string Etiqueta { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
