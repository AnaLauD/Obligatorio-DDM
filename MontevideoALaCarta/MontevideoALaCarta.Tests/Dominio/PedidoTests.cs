using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Tests.Dominio
{
    public class PedidoTests
    {
        [Fact]
        public void Constructor_CalculaTotalDesdePreciosYCantidades()
        {
            var cliente = new Cliente("Ana Pérez", "ana@example.com");
            var restaurante = new Restaurante("La Esquina Criolla", "Uruguaya", "Centro", "18 de Julio 1000");
            var chivito = new ProductoMenu(restaurante, "Chivito", "Platos", null, 650m);
            var limonada = new ProductoMenu(restaurante, "Limonada", "Bebidas", null, 150m);

            var pedido = new Pedido(
                cliente,
                restaurante,
                null,
                new[] { (chivito, 2), (limonada, 1) },
                DateTime.UtcNow);

            Assert.Equal(1450m, pedido.Total);
            Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
            Assert.Equal("Chivito", pedido.Detalles.First().NombreProducto);
        }

        [Fact]
        public void Pedido_SoloPermiteTransicionesEnOrden()
        {
            var pedido = CrearPedido();

            Assert.Throws<ExcepcionDeDominio>(() => pedido.MarcarListo());

            pedido.Confirmar();
            pedido.IniciarPreparacion();
            pedido.MarcarListo();
            pedido.Entregar();

            Assert.Equal(EstadoPedido.Entregado, pedido.Estado);
            Assert.Throws<ExcepcionDeDominio>(() => pedido.Cancelar());
        }

        [Fact]
        public void Constructor_RechazaPedidoSinProductos()
        {
            var cliente = new Cliente("Ana Pérez", "ana@example.com");
            var restaurante = new Restaurante("La Esquina Criolla", "Uruguaya", "Centro", "18 de Julio 1000");

            Assert.Throws<ExcepcionDeDominio>(() =>
                new Pedido(cliente, restaurante, null, Array.Empty<(ProductoMenu, int)>(), DateTime.UtcNow));
        }

        private static Pedido CrearPedido()
        {
            var cliente = new Cliente("Ana Pérez", "ana@example.com");
            var restaurante = new Restaurante("La Esquina Criolla", "Uruguaya", "Centro", "18 de Julio 1000");
            var producto = new ProductoMenu(restaurante, "Chivito", "Platos", null, 650m);
            return new Pedido(cliente, restaurante, null, new[] { (producto, 1) }, DateTime.UtcNow);
        }
    }
}
