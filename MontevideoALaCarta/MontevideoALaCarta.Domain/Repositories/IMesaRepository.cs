using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IMesaRepository
    {
        Task<Mesa?> ObtenerPorId(int id);
        Task<Mesa?> ObtenerConJerarquiaYReservas(int id, DateTime fecha);
        Task<(IReadOnlyList<Mesa> Items, int Total)> ObtenerPaginado(
    int pagina,
    int tamanioPagina,
    string? nombre = null,
    bool? inactiva = null,
    int? restauranteId = null);
        Task Guardar(Mesa mesa);
    }
}