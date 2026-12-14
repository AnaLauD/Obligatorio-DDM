using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IProductoMenuRepository
    {
        Task<ProductoMenu?> ObtenerPorId(int id);
        Task<IReadOnlyList<ProductoMenu>> ListarPorRestaurante(int restauranteId, bool soloDisponibles = true);
        Task Guardar(ProductoMenu producto);
    }
}
