using Microsoft.EntityFrameworkCore;
using TechSolutionsTI.Models;

namespace TechSolutionsTI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<SucursalCliente> SucursalesCliente { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tecnico> Tecnicos { get; set; }
        public DbSet<CategoriaServicio> CategoriasServicio { get; set; }
        public DbSet<ActivoTecnologico> ActivosTecnologicos { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<AsignacionTicket> AsignacionesTicket { get; set; }
        public DbSet<ProblemaAdicionalTicket> ProblemasAdicionalesTicket { get; set; }

        // ===== Grupo 1 =====
        public DbSet<EmpresaSoporte> EmpresasSoporte { get; set; }
        public DbSet<ContactoCliente> ContactosCliente { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<UsuarioRol> UsuariosRol { get; set; }

        // ===== Grupo 2 =====
        public DbSet<ContratoServicio> ContratosServicio { get; set; }
        public DbSet<SLA> AcuerdosSLA { get; set; }
        public DbSet<DetalleTicket> DetallesTicket { get; set; }
        public DbSet<MantenimientoPreventivo> MantenimientosPreventivos { get; set; }
        public DbSet<MantenimientoCorrectivo> MantenimientosCorrectivos { get; set; }

        // ===== Grupo 3 =====
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<Repuesto> Repuestos { get; set; }
        public DbSet<UsoRepuesto> UsosRepuesto { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }

        // ===== Grupo 4 =====
        public DbSet<HistorialAcceso> HistorialesAcceso { get; set; }
        public DbSet<AuditoriaSistema> AuditoriasSistema { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<SucursalCliente>().ToTable("SucursalCliente");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Tecnico>().ToTable("Tecnico");
            modelBuilder.Entity<CategoriaServicio>().ToTable("CategoriaServicio");
            modelBuilder.Entity<ActivoTecnologico>().ToTable("ActivoTecnologico");
            modelBuilder.Entity<Ticket>().ToTable("Ticket");
            modelBuilder.Entity<AsignacionTicket>().ToTable("AsignacionTicket");
            modelBuilder.Entity<ProblemaAdicionalTicket>().ToTable("ProblemaAdicionalTicket");
            modelBuilder.Entity<EmpresaSoporte>().ToTable("EmpresaSoporte");
            modelBuilder.Entity<ContactoCliente>().ToTable("ContactoCliente");
            modelBuilder.Entity<Rol>().ToTable("Rol");
            modelBuilder.Entity<Permiso>().ToTable("Permiso");
            modelBuilder.Entity<UsuarioRol>().ToTable("UsuarioRol");
            modelBuilder.Entity<ContratoServicio>().ToTable("ContratoServicio");
            modelBuilder.Entity<SLA>().ToTable("SLA");
            modelBuilder.Entity<DetalleTicket>().ToTable("DetalleTicket");
            modelBuilder.Entity<MantenimientoPreventivo>().ToTable("MantenimientoPreventivo");
            modelBuilder.Entity<MantenimientoCorrectivo>().ToTable("MantenimientoCorrectivo");
            modelBuilder.Entity<Inventario>().ToTable("Inventario");
            modelBuilder.Entity<Repuesto>().ToTable("Repuesto");
            modelBuilder.Entity<UsoRepuesto>().ToTable("UsoRepuesto");
            modelBuilder.Entity<Documento>().ToTable("Documento");
            modelBuilder.Entity<Notificacion>().ToTable("Notificacion");
            modelBuilder.Entity<HistorialAcceso>().ToTable("HistorialAcceso");
            modelBuilder.Entity<AuditoriaSistema>().ToTable("AuditoriaSistema");

            modelBuilder.Entity<Cliente>().HasIndex(c => c.Rnc).IsUnique();
            modelBuilder.Entity<SucursalCliente>().HasIndex(s => s.CodigoSucursal).IsUnique();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Correo).IsUnique();
            modelBuilder.Entity<Tecnico>().HasIndex(t => t.CodigoTecnico).IsUnique();
            modelBuilder.Entity<Tecnico>().HasIndex(t => t.Cedula).IsUnique();
            modelBuilder.Entity<ActivoTecnologico>().HasIndex(a => a.CodigoActivo).IsUnique();
            modelBuilder.Entity<ActivoTecnologico>().HasIndex(a => a.NumeroSerie).IsUnique();
            modelBuilder.Entity<Ticket>().HasIndex(t => t.NumeroTicket).IsUnique();
            modelBuilder.Entity<Rol>().HasIndex(r => r.NombreRol).IsUnique();
            modelBuilder.Entity<ContratoServicio>().HasIndex(c => c.NumeroContrato).IsUnique();
            modelBuilder.Entity<Inventario>().HasIndex(i => i.CodigoArticulo).IsUnique();

            modelBuilder.Entity<SucursalCliente>()
                .HasOne(s => s.Cliente).WithMany(c => c.Sucursales)
                .HasForeignKey(s => s.ClienteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivoTecnologico>()
                .HasOne(a => a.Cliente).WithMany(c => c.ActivosTecnologicos)
                .HasForeignKey(a => a.ClienteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivoTecnologico>()
                .HasOne(a => a.Sucursal).WithMany(s => s.ActivosTecnologicos)
                .HasForeignKey(a => a.SucursalId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Cliente).WithMany(c => c.Tickets)
                .HasForeignKey(t => t.ClienteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Sucursal).WithMany(s => s.Tickets)
                .HasForeignKey(t => t.SucursalId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Categoria).WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CategoriaId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CategoriaServicio>()
                .HasOne(c => c.Usuario).WithMany(u => u.CategoriasRegistradas)
                .HasForeignKey(c => c.UsuarioRegistro).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignacionTicket>()
                .HasOne(a => a.Ticket).WithMany(t => t.Asignaciones)
                .HasForeignKey(a => a.TicketId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignacionTicket>()
                .HasOne(a => a.Tecnico).WithMany(t => t.Asignaciones)
                .HasForeignKey(a => a.TecnicoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProblemaAdicionalTicket>()
                .HasOne(p => p.Ticket).WithMany(t => t.ProblemasAdicionales)
                .HasForeignKey(p => p.TicketId).OnDelete(DeleteBehavior.Cascade);

            // ===== Grupo 1 =====
            modelBuilder.Entity<ContactoCliente>()
                .HasOne(c => c.Cliente).WithMany()
                .HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Usuario).WithMany(u => u.RolesAsignados)
                .HasForeignKey(ur => ur.UsuarioId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Rol).WithMany(r => r.UsuariosAsignados)
                .HasForeignKey(ur => ur.RolId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.UsuarioQueAsigno).WithMany()
                .HasForeignKey(ur => ur.AsignadoPor)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // ===== Grupo 2 =====
            modelBuilder.Entity<ContratoServicio>()
                .HasOne(c => c.Cliente).WithMany()
                .HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SLA>()
                .HasOne(s => s.Contrato).WithMany(c => c.AcuerdosSLA)
                .HasForeignKey(s => s.ContratoId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleTicket>()
                .HasOne(d => d.Ticket).WithMany()
                .HasForeignKey(d => d.TicketId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleTicket>()
                .HasOne(d => d.Usuario).WithMany()
                .HasForeignKey(d => d.UsuarioId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MantenimientoPreventivo>()
                .HasOne(m => m.Activo).WithMany()
                .HasForeignKey(m => m.ActivoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MantenimientoPreventivo>()
                .HasOne(m => m.Tecnico).WithMany()
                .HasForeignKey(m => m.TecnicoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MantenimientoCorrectivo>()
                .HasOne(m => m.Activo).WithMany()
                .HasForeignKey(m => m.ActivoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MantenimientoCorrectivo>()
                .HasOne(m => m.Ticket).WithMany()
                .HasForeignKey(m => m.TicketId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MantenimientoCorrectivo>()
                .HasOne(m => m.Tecnico).WithMany()
                .HasForeignKey(m => m.TecnicoId).OnDelete(DeleteBehavior.Restrict);

            // ===== Grupo 3 =====
            modelBuilder.Entity<Repuesto>()
                .HasOne(r => r.Inventario).WithMany(i => i.Repuestos)
                .HasForeignKey(r => r.InventarioId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsoRepuesto>()
                .HasOne(u => u.Ticket).WithMany()
                .HasForeignKey(u => u.TicketId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsoRepuesto>()
                .HasOne(u => u.Repuesto).WithMany()
                .HasForeignKey(u => u.RepuestoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UsoRepuesto>()
                .HasOne(u => u.Tecnico).WithMany()
                .HasForeignKey(u => u.TecnicoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Documento>()
                .HasOne(d => d.Cliente).WithMany()
                .HasForeignKey(d => d.ClienteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Documento>()
                .HasOne(d => d.Usuario).WithMany()
                .HasForeignKey(d => d.UsuarioId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Usuario).WithMany()
                .HasForeignKey(n => n.UsuarioId).OnDelete(DeleteBehavior.Cascade);

            // ===== Grupo 4 =====
            modelBuilder.Entity<HistorialAcceso>()
                .HasOne(h => h.Usuario).WithMany()
                .HasForeignKey(h => h.UsuarioId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AuditoriaSistema>()
                .HasOne(a => a.Usuario).WithMany()
                .HasForeignKey(a => a.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
