namespace MontevideoALaCarta.Application.DTOs
{
    public class PaginadoDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int PaginaActual { get; set; }
        public int TamanioPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas => TamanioPagina > 0
            ? (int)Math.Ceiling((double)TotalRegistros / TamanioPagina)
            : 0;
    }
}