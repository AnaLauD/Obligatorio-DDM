using MontevideoALaCarta.Application.Notificaciones;
using Microsoft.Extensions.Logging;

namespace MontevideoALaCarta.Infrastructure.Notificaciones
{
    public class NotificadorLog : IObservadorReserva
    {
        private readonly ILogger<NotificadorLog> _logger;

        public NotificadorLog(ILogger<NotificadorLog> logger)
        {
            _logger = logger;
        }

        public Task Actualizar(EventoReserva evento)
        {
            _logger.LogInformation(
                "[NOTIFICACIÓN - {TipoEvento}] Reserva #{ReservaId} | Cliente: {Cliente} ({Email}) | Mesa: {Mesa} | Fecha: {Fecha:dd/MM/yyyy} {Hora} ({Duracion}h) | Estado: {Estado} | Total: ${Total} | Reintegro: ${Reintegro}",
                evento.TipoEvento,
                evento.ReservaId,
                evento.ClienteNombre,
                evento.ClienteEmail,
                evento.MesaNombre,
                evento.Fecha,
                evento.HoraInicio,
                evento.DuracionHoras,
                evento.EstadoActual,
                evento.MontoTotal,
                evento.MontoReintegrado);

            return Task.CompletedTask;
        }
    }
}