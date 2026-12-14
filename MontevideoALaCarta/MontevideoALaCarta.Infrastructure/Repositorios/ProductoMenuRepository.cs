using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.Repositorios
{
    public class ProductoMenuRepository : IProductoMenuRepository
    {
        private readonly AppDbContext _context;

        public ProductoMenuRepository(AppDbContext context) => _context = context;

        public Task<ProductoMenu?> ObtenerPorId(int id) =>
            _context.ProductosMenu.Include(p => p.Restaurante).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IReadOnlyList<ProductoMenu>> ListarPorRestaurante(int restauranteId, bool soloDisponibles = true)
        {
            var query = _context.ProductosMenu.Where(p => p.RestauranteId == restauranteId);
            if (soloDisponibles)
                query = query.Where(p => p.Disponible);

            return await query.OrderBy(p => p.Categoria).ThenBy(p => p.Nombre).ToListAsync();
        }

        public Task Guardar(ProductoMenu producto) => _context.ProductosMenu.AddAsync(producto).AsTask();
    }
}
