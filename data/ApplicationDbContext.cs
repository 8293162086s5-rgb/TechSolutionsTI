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

        // Un DbSet por cada una de las 8 entidades = una tabla en la base de datos
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<SucursalCliente> SucursalesCliente { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tecnico> Tecnicos { get; set; }
        public DbSet<CategoriaServicio> CategoriasServicio { get; set; }
        public DbSet<ActivoTecnologico> ActivosTecnologicos { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<AsignacionTicket> AsignacionesTicket { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================== Nombres de tabla exactos (coinciden con el script SQL) ==================
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<SucursalCliente>().ToTable("SucursalCliente");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Tecnico>().ToTable("Tecnico");
            modelBuilder.Entity<CategoriaServicio>().ToTable("CategoriaServicio");
            modelBuilder.Entity<ActivoTecnologico>().ToTable("ActivoTecnologico");
            modelBuilder.Entity<Ticket>().ToTable("Ticket");
            modelBuilder.Entity<AsignacionTicket>().ToTable("AsignacionTicket");

            // ================== Restricciones UNIQUE (igual que en el script SQL) ==================
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Rnc)
                .IsUnique();

            modelBuilder.Entity<SucursalCliente>()
                .HasIndex(s => s.CodigoSucursal)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Tecnico>()
                .HasIndex(t => t.CodigoTecnico)
                .IsUnique();

            modelBuilder.Entity<Tecnico>()
                .HasIndex(t => t.Cedula)
                .IsUnique();

            modelBuilder.Entity<ActivoTecnologico>()
                .HasIndex(a => a.CodigoActivo)
                .IsUnique();

            modelBuilder.Entity<ActivoTecnologico>()
                .HasIndex(a => a.NumeroSerie)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.NumeroTicket)
                .IsUnique();

            // ================== Relaciones (para evitar borrados en cascada no deseados) ==================
            modelBuilder.Entity<SucursalCliente>()
                .HasOne(s => s.Cliente)
                .WithMany(c => c.Sucursales)
                .HasForeignKey(s => s.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivoTecnologico>()
                .HasOne(a => a.Cliente)
                .WithMany(c => c.ActivosTecnologicos)
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivoTecnologico>()
                .HasOne(a => a.Sucursal)
                .WithMany(s => s.ActivosTecnologicos)
                .HasForeignKey(a => a.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Cliente)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Sucursal)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.SucursalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Categoria)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CategoriaServicio>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.CategoriasRegistradas)
                .HasForeignKey(c => c.UsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignacionTicket>()
                .HasOne(a => a.Ticket)
                .WithMany(t => t.Asignaciones)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignacionTicket>()
                .HasOne(a => a.Tecnico)
                .WithMany(t => t.Asignaciones)
                .HasForeignKey(a => a.TecnicoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
