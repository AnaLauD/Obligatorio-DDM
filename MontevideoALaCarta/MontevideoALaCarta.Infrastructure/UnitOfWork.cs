using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using MontevideoALaCarta.Infrastructure.Repositorios;

namespace MontevideoALaCarta.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IMesaRepository? _mesaRepository;
        private IClienteRepository? _clienteRepository;
        private IReservaRepository? _reservaRepository;
        private IRestauranteRepository? _restauranteRepository;
        private IProductoMenuRepository? _productoMenuRepository;
        private IPedidoRepository? _pedidoRepository;
        private IUsuarioRepository? _usuarioRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IMesaRepository MesaRepository =>
            _mesaRepository ??= new MesaRepository(_context);

        public IClienteRepository ClienteRepository =>
            _clienteRepository ??= new ClienteRepository(_context);

        public IReservaRepository ReservaRepository =>
            _reservaRepository ??= new ReservaRepository(_context);

        public IRestauranteRepository RestauranteRepository =>
            _restauranteRepository ??= new RestauranteRepository(_context);

        public IProductoMenuRepository ProductoMenuRepository =>
            _productoMenuRepository ??= new ProductoMenuRepository(_context);

        public IPedidoRepository PedidoRepository =>
            _pedidoRepository ??= new PedidoRepository(_context);
        
        public IUsuarioRepository UsuarioRepository =>
            _usuarioRepository ??= new UsuarioRepository(_context);

        public async Task<int> Commit()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}