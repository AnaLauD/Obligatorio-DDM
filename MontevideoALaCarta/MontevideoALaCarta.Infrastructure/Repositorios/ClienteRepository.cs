using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.Repositorios
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<Cliente?> ObtenerPorEmail(string email)
        {
            var normalizado = email.Trim().ToLowerInvariant();
            return await _context.Clientes.FirstOrDefaultAsync(s => s.Email == normalizado);
        }

        public async Task<(List<Cliente> Items, int TotalRegistros)> ObtenerPaginado(int pagina, int tamanioPagina)
        {
            var query = _context.Clientes.AsQueryable();

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(s => s.Id)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            return (items, total);
        }

        public async Task Guardar(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
        }
    }
}