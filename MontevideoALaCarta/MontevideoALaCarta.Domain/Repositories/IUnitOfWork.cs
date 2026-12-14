namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IMesaRepository MesaRepository { get; }
        IClienteRepository ClienteRepository { get; }
        IReservaRepository ReservaRepository { get; }
        IRestauranteRepository RestauranteRepository { get; }
        IProductoMenuRepository ProductoMenuRepository { get; }
        IPedidoRepository PedidoRepository { get; }
        IUsuarioRepository UsuarioRepository { get; }
        Task<int> Commit();
    }
}