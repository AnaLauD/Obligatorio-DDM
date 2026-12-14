using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IRestauranteRepository
    {
        Task<Restaurante?> ObtenerPorId(int id);
        Task<IReadOnlyList<Restaurante>> Listar(bool soloActivos = true);
        Task Guardar(Restaurante restaurante);
    }
}
