using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.Repositorios
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context) => _context = context;

        public Task<Pedido?> ObtenerPorId(int id) =>
            _context.Pedidos
                .Include(p => p.Detalles)
                .Include(p => p.Cliente)
                .Include(p => p.Restaurante)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IReadOnlyList<Pedido>> ListarPorCliente(int clienteId) =>
            await _context.Pedidos
                .Include(p => p.Detalles)
                .Include(p => p.Cliente)
                .Include(p => p.Restaurante)
                .Where(p => p.ClienteId == clienteId)
                .OrderByDescending(p => p.CreadoUtc)
                .ToListAsync();

        public async Task<IReadOnlyList<Pedido>> ListarTodos(EstadoPedido? estado = null)
        {
            var query = _context.Pedidos
                .Include(p => p.Detalles)
                .Include(p => p.Cliente)
                .Include(p => p.Restaurante)
                .AsQueryable();

            if (estado.HasValue)
                query = query.Where(p => p.Estado == estado.Value);

            return await query.OrderByDescending(p => p.CreadoUtc).ToListAsync();
        }

        public async Task<IReadOnlyList<Pedido>> ListarPorRangoFechas(DateTime desde, DateTime hasta) =>
            await _context.Pedidos
                .Include(p => p.Restaurante)
                .Include(p => p.Detalles)
                .Where(p => p.CreadoUtc >= desde && p.CreadoUtc < hasta)
                .ToListAsync();

        public Task Guardar(Pedido pedido) => _context.Pedidos.AddAsync(pedido).AsTask();
    }
}
