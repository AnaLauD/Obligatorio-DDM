using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.DTOs
{
    public class CrearPedidoDto
    {
        public int ClienteId { get; set; }
        public int RestauranteId { get; set; }
        public int? MesaId { get; set; }
        public List<CrearDetallePedidoDto> Productos { get; set; } = new();
    }

    public class CrearDetallePedidoDto
    {
        public int ProductoMenuId { get; set; }
        public int Cantidad { get; set; }
    }

    public class CambiarEstadoPedidoDto
    {
        public EstadoPedido Estado { get; set; }
    }

    public class PedidoDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public int RestauranteId { get; set; }
        public string RestauranteNombre { get; set; } = null!;
        public int? MesaId { get; set; }
        public DateTime CreadoUtc { get; set; }
        public EstadoPedido Estado { get; set; }
        public decimal Total { get; set; }
        public List<DetallePedidoDto> Detalles { get; set; } = new();
    }

    public class DetallePedidoDto
    {
        public int ProductoMenuId { get; set; }
        public string NombreProducto { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
