namespace MontevideoALaCarta.Application.DTOs
{
    public class CrearRestauranteDto
    {
        public string Nombre { get; set; } = null!;
        public string TipoCocina { get; set; } = null!;
        public string Barrio { get; set; } = null!;
        public string Direccion { get; set; } = null!;
    }

    public class RestauranteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string TipoCocina { get; set; } = null!;
        public string Barrio { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public bool Activo { get; set; }
    }
}
