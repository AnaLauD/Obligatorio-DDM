using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.Repositorios
{
    public class RestauranteRepository : IRestauranteRepository
    {
        private readonly AppDbContext _context;

        public RestauranteRepository(AppDbContext context) => _context = context;

        public Task<Restaurante?> ObtenerPorId(int id) =>
            _context.Restaurantes.FirstOrDefaultAsync(r => r.Id == id);

        public async Task<IReadOnlyList<Restaurante>> Listar(bool soloActivos = true)
        {
            var query = _context.Restaurantes.AsQueryable();
            if (soloActivos)
                query = query.Where(r => r.Activo);

            return await query.OrderBy(r => r.Nombre).ToListAsync();
        }

        public Task Guardar(Restaurante restaurante) => _context.Restaurantes.AddAsync(restaurante).AsTask();
    }
}
