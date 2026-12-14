using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Services
{
    public class PedidoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRelojSistema _reloj;

        public PedidoService(IUnitOfWork unitOfWork, IRelojSistema reloj)
        {
            _unitOfWork = unitOfWork;
            _reloj = reloj;
        }

        public async Task<PedidoDto> Crear(CrearPedidoDto dto)
        {
            if (dto.Productos is null || dto.Productos.Count == 0)
                throw new ExcepcionDeDominio("El pedido debe incluir al menos un producto.");

            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(dto.ClienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", dto.ClienteId);
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(dto.RestauranteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", dto.RestauranteId);
            Mesa? mesa = dto.MesaId.HasValue
                ? await _unitOfWork.MesaRepository.ObtenerPorId(dto.MesaId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Mesa", dto.MesaId.Value)
                : null;

            var lineas = new List<(ProductoMenu Producto, int Cantidad)>();
            foreach (var linea in dto.Productos)
            {
                var producto = await _unitOfWork.ProductoMenuRepository.ObtenerPorId(linea.ProductoMenuId)
                    ?? throw new ExcepcionEntidadNoEncontrada("Producto de menú", linea.ProductoMenuId);
                lineas.Add((producto, linea.Cantidad));
            }

            var pedido = new Pedido(cliente, restaurante, mesa, lineas, _reloj.UtcNow);
            await _unitOfWork.PedidoRepository.Guardar(pedido);
            await _unitOfWork.Commit();
            return Mapear(pedido);
        }

        public async Task<PedidoDto> ObtenerPorId(int id)
        {
            var pedido = await _unitOfWork.PedidoRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Pedido", id);
            return Mapear(pedido);
        }

        public async Task<IReadOnlyList<PedidoDto>> ListarPorCliente(int clienteId)
        {
            _ = await _unitOfWork.ClienteRepository.ObtenerPorId(clienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", clienteId);
            return (await _unitOfWork.PedidoRepository.ListarPorCliente(clienteId)).Select(Mapear).ToList();
        }

        public async Task<IReadOnlyList<PedidoDto>> ListarTodos(EstadoPedido? estado = null) =>
            (await _unitOfWork.PedidoRepository.ListarTodos(estado)).Select(Mapear).ToList();

        public async Task<PedidoDto> CambiarEstado(int id, EstadoPedido nuevoEstado)
        {
            var pedido = await _unitOfWork.PedidoRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Pedido", id);

            switch (nuevoEstado)
            {
                case EstadoPedido.Confirmado:
                    pedido.Confirmar();
                    break;
                case EstadoPedido.EnPreparacion:
                    pedido.IniciarPreparacion();
                    break;
                case EstadoPedido.Listo:
                    pedido.MarcarListo();
                    break;
                case EstadoPedido.Entregado:
                    pedido.Entregar();
                    break;
                case EstadoPedido.Cancelado:
                    pedido.Cancelar();
                    break;
                default:
                    throw new ExcepcionDeDominio("El estado solicitado no es una transición válida.");
            }

            await _unitOfWork.Commit();
            return Mapear(pedido);
        }

        private static PedidoDto Mapear(Pedido pedido) => new()
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            ClienteNombre = pedido.Cliente.Nombre,
            RestauranteId = pedido.RestauranteId,
            RestauranteNombre = pedido.Restaurante.Nombre,
            MesaId = pedido.MesaId,
            CreadoUtc = pedido.CreadoUtc,
            Estado = pedido.Estado,
            Total = pedido.Total,
            Detalles = pedido.Detalles.Select(d => new DetallePedidoDto
            {
                ProductoMenuId = d.ProductoMenuId,
                NombreProducto = d.NombreProducto,
                PrecioUnitario = d.PrecioUnitario,
                Cantidad = d.Cantidad,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
