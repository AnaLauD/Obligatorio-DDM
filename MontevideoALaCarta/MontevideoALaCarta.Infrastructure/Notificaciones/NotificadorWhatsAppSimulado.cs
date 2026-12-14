using MontevideoALaCarta.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace MontevideoALaCarta.Infrastructure.Notificaciones
{
    public class NotificadorWhatsAppSimulado : IObservadorReserva
    {
        private readonly ILogger<NotificadorWhatsAppSimulado> _logger;

        public NotificadorWhatsAppSimulado(ILogger<NotificadorWhatsAppSimulado> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[WHATSAPP -> {Cliente}] Reserva #{ReservaId} ({TipoEvento}): {Mesa} el {Fecha:dd/MM/yyyy} {Hora}. Estado: {Estado}.",
                evento.ClienteNombre,
                evento.ReservaId,
                evento.TipoEvento,
                evento.MesaNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.EstadoActual);

            return Task.CompletedTask;
        }
    }
}