using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class ProductoMenu
    {
        public int Id { get; private set; }
        public int RestauranteId { get; private set; }
        public Restaurante Restaurante { get; private set; } = null!;
        public string Nombre { get; private set; } = null!;
        public string Categoria { get; private set; } = null!;
        public string? Descripcion { get; private set; }
        public decimal Precio { get; private set; }
        public bool Disponible { get; private set; }

        private ProductoMenu() { }

        public ProductoMenu(Restaurante restaurante, string nombre, string categoria, string? descripcion, decimal precio)
        {
            if (restaurante is null)
                throw new ExcepcionDeDominio("El restaurante del producto es obligatorio.");
            if (!restaurante.Activo)
                throw new ExcepcionDeDominio("No se pueden agregar productos a un restaurante inactivo.");
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(categoria))
                throw new ExcepcionDeDominio("El nombre y la categoría del producto son obligatorios.");
            if (precio <= 0)
                throw new ExcepcionDeDominio("El precio del producto debe ser mayor que cero.");

            Restaurante = restaurante;
            RestauranteId = restaurante.Id;
            Nombre = nombre.Trim();
            Categoria = categoria.Trim();
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
            Precio = Math.Round(precio, 2, MidpointRounding.AwayFromZero);
            Disponible = true;
        }

        public void CambiarDisponibilidad(bool disponible) => Disponible = disponible;
    }
}
