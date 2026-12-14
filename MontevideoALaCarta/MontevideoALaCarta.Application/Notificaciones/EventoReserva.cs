using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.Notificaciones
{
    public class EventoReserva
    {
        public int ReservaId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteEmail { get; set; } = string.Empty;
        public string MesaNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public int DuracionHoras { get; set; }
        public EstadoReserva EstadoActual { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoReintegrado { get; set; }
        public string TipoEvento { get; set; } = string.Empty; // "Creada", "Confirmada", "Cancelada", "Vencida"
    }
}