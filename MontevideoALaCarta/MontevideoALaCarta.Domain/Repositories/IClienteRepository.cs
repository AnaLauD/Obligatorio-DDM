using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IClienteRepository
    {
        Task<Cliente?> ObtenerPorId(int id);
        Task<Cliente?> ObtenerPorEmail(string email);
        Task<(List<Cliente> Items, int TotalRegistros)> ObtenerPaginado(int pagina, int tamanioPagina);
        Task Guardar(Cliente cliente);
    }
}