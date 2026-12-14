using MontevideoALaCarta.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace MontevideoALaCarta.Infrastructure.Notificaciones
{
    public class NotificadorEmailSimulado : IObservadorReserva
    {
        private readonly ILogger<NotificadorEmailSimulado> _logger;

        public NotificadorEmailSimulado(ILogger<NotificadorEmailSimulado> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[EMAIL -> {Email}] Asunto: Reserva #{ReservaId} {TipoEvento}. Estimado/a {Cliente}, su reserva en {Mesa} para el {Fecha:dd/MM/yyyy} a las {Hora} se encuentra en estado {Estado}.",
                evento.ClienteEmail,
                evento.ReservaId,
                evento.TipoEvento,
                evento.ClienteNombre,
                evento.MesaNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.EstadoActual);

            return Task.CompletedTask;
        }
    }
}