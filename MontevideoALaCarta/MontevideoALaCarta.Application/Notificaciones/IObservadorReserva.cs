namespace MontevideoALaCarta.Application.Notificaciones
{
    public interface IObservadorReserva
    {
        Task Actualizar(EventoReserva evento);
    }
}