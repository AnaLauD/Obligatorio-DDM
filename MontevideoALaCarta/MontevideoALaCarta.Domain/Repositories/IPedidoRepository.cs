using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IPedidoRepository
    {
        Task<Pedido?> ObtenerPorId(int id);
        Task<IReadOnlyList<Pedido>> ListarPorCliente(int clienteId);
        Task<IReadOnlyList<Pedido>> ListarTodos(EstadoPedido? estado = null);
        Task<IReadOnlyList<Pedido>> ListarPorRangoFechas(DateTime desde, DateTime hasta);
        Task Guardar(Pedido pedido);
    }
}
