using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class Pedido
    {
        private readonly List<DetallePedido> _detalles = new();

        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public Cliente Cliente { get; private set; } = null!;
        public int RestauranteId { get; private set; }
        public Restaurante Restaurante { get; private set; } = null!;
        public int? MesaId { get; private set; }
        public Mesa? Mesa { get; private set; }
        public DateTime CreadoUtc { get; private set; }
        public EstadoPedido Estado { get; private set; }
        public decimal Total => _detalles.Sum(d => d.Subtotal);
        public IReadOnlyCollection<DetallePedido> Detalles => _detalles;

        private Pedido() { }

        public Pedido(
            Cliente cliente,
            Restaurante restaurante,
            Mesa? mesa,
            IEnumerable<(ProductoMenu Producto, int Cantidad)> productos,
            DateTime creadoUtc)
        {
            if (cliente is null || !cliente.PuedeReservar())
                throw new ExcepcionDeDominio("Se requiere un cliente habilitado para realizar el pedido.");
            if (restaurante is null || !restaurante.Activo)
                throw new ExcepcionDeDominio("El restaurante no está disponible.");
            if (mesa is not null && (mesa.Inactiva || mesa.RestauranteId != restaurante.Id))
                throw new ExcepcionDeDominio("La mesa seleccionada no está disponible en este restaurante.");

            var lineas = productos?.ToList() ?? throw new ExcepcionDeDominio("El pedido debe incluir productos.");
            if (lineas.Count == 0)
                throw new ExcepcionDeDominio("El pedido debe incluir al menos un producto.");
            if (lineas.Any(x => x.Producto is null || x.Producto.RestauranteId != restaurante.Id))
                throw new ExcepcionDeDominio("Todos los productos deben pertenecer al restaurante seleccionado.");

            Cliente = cliente;
            ClienteId = cliente.Id;
            Restaurante = restaurante;
            RestauranteId = restaurante.Id;
            Mesa = mesa;
            MesaId = mesa?.Id;
            CreadoUtc = creadoUtc;
            Estado = EstadoPedido.Pendiente;
            _detalles.AddRange(lineas.Select(x => new DetallePedido(x.Producto, x.Cantidad)));
        }

        public void Confirmar()
        {
            ExigirEstado(EstadoPedido.Pendiente);
            Estado = EstadoPedido.Confirmado;
        }

        public void IniciarPreparacion()
        {
            ExigirEstado(EstadoPedido.Confirmado);
            Estado = EstadoPedido.EnPreparacion;
        }

        public void MarcarListo()
        {
            ExigirEstado(EstadoPedido.EnPreparacion);
            Estado = EstadoPedido.Listo;
        }

        public void Entregar()
        {
            ExigirEstado(EstadoPedido.Listo);
            Estado = EstadoPedido.Entregado;
        }

        public void Cancelar()
        {
            if (Estado is EstadoPedido.EnPreparacion or EstadoPedido.Listo or EstadoPedido.Entregado or EstadoPedido.Cancelado)
                throw new ExcepcionDeDominio($"No se puede cancelar un pedido en estado '{Estado}'.");

            Estado = EstadoPedido.Cancelado;
        }

        private void ExigirEstado(EstadoPedido esperado)
        {
            if (Estado != esperado)
                throw new ExcepcionDeDominio($"La transición requiere que el pedido esté en estado '{esperado}'.");
        }
    }
}
