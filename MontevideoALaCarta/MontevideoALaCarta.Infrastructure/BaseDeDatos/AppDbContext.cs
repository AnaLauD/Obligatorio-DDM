using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Mesa> Mesas => Set<Mesa>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Reserva> Reservas => Set<Reserva>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Restaurante> Restaurantes => Set<Restaurante>();
        public DbSet<ProductoMenu> ProductosMenu => Set<ProductoMenu>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}