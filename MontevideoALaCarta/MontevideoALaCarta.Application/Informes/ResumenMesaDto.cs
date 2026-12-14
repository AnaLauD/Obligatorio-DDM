namespace MontevideoALaCarta.Application.Informes
{
    public class ResumenMesaDto
    {
        public int MesaId { get; set; }
        public string NombreMesa { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
        public int HorasReservadas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}