using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class DetallePedido
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public int ProductoMenuId { get; private set; }
        public string NombreProducto { get; private set; } = null!;
        public decimal PrecioUnitario { get; private set; }
        public int Cantidad { get; private set; }
        public decimal Subtotal => PrecioUnitario * Cantidad;

        private DetallePedido() { }

        internal DetallePedido(ProductoMenu producto, int cantidad)
        {
            if (producto is null || !producto.Disponible)
                throw new ExcepcionDeDominio("El producto no está disponible.");
            if (cantidad <= 0 || cantidad > 99)
                throw new ExcepcionDeDominio("La cantidad debe estar entre 1 y 99.");

            ProductoMenuId = producto.Id;
            NombreProducto = producto.Nombre;
            PrecioUnitario = producto.Precio;
            Cantidad = cantidad;
        }
    }
}
