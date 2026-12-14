using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.Repositorios
{
    public class MesaRepository : IMesaRepository
    {
        private readonly AppDbContext _context;

        public MesaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Mesa?> ObtenerPorId(int id)
        {
            return await _context.Mesas
                .Include(e => e.SubMesas)
                .Include(e => e.MesaPadre)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Mesa?> ObtenerConJerarquiaYReservas(int id, DateTime fecha)
        {
            var fechaSolo = fecha.Date;

            return await _context.Mesas
                .Include(e => e.Reservas.Where(r => r.Fecha == fechaSolo))
                .Include(e => e.MesaPadre)
                    .ThenInclude(p => p!.Reservas.Where(r => r.Fecha == fechaSolo))
                .Include(e => e.SubMesas)
                    .ThenInclude(s => s.Reservas.Where(r => r.Fecha == fechaSolo))
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<(IReadOnlyList<Mesa> Items, int Total)> ObtenerPaginado(
    int pagina,
    int tamanioPagina,
    string? nombre = null,
    bool? inactiva = null,
    int? restauranteId = null)
        {
            var query = _context.Mesas
                .Include(e => e.SubMesas)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var termino = nombre.Trim();
                query = query.Where(e => e.Nombre.Contains(termino));
            }

            if (inactiva.HasValue)
            {
                query = query.Where(e => e.Inactiva == inactiva.Value);
            }
            if (restauranteId.HasValue)
                query = query.Where(e => e.RestauranteId == restauranteId.Value);

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.Id)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            return (items, total);
        }

        public async Task Guardar(Mesa mesa)
        {
            await _context.Mesas.AddAsync(mesa);
        }
    }
}