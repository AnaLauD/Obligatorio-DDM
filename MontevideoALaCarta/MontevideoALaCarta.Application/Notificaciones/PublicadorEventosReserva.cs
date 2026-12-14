namespace MontevideoALaCarta.Application.Notificaciones
{
    public class PublicadorEventosReserva
    {
        private readonly List<IObservadorReserva> _observadores = new();

        public PublicadorEventosReserva(IEnumerable<IObservadorReserva>? observadores = null)
        {
            if (observadores != null)
                _observadores.AddRange(observadores);
        }

        public void Suscribir(IObservadorReserva observador)
        {
            if (observador is not null && !_observadores.Contains(observador))
                _observadores.Add(observador);
        }

        public void Desuscribir(IObservadorReserva observador)
        {
            _observadores.Remove(observador);
        }

        public async Task Notificar(EventoReserva evento)
        {
            foreach (var observador in _observadores)
            {
                try
                {
                    await observador.Actualizar(evento);
                }
                catch
                {
                    // Se aísla el fallo de un canal para que nunca aborte ni deshaga la reserva
                }
            }
        }
    }
}