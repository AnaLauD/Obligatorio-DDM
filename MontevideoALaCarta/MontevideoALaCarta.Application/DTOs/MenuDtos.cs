namespace MontevideoALaCarta.Application.DTOs
{
    public class CrearProductoMenuDto
    {
        public int RestauranteId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
    }

    public class ProductoMenuDto
    {
        public int Id { get; set; }
        public int RestauranteId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }
    }
}
