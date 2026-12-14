using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.DTOs
{
    public class CrearReservaDto
    {
        public int ClienteId { get; set; }
        public int MesaId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
    }

    public class CancelarReservaDto
    {
        public decimal PorcentajeReintegroMenos24Hs { get; set; } = 50m;
    }

    public class ReservaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoReintegrado { get; set; }
        public EstadoReserva Estado { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int MesaId { get; set; }
        public string MesaNombre { get; set; } = string.Empty;
    }
}