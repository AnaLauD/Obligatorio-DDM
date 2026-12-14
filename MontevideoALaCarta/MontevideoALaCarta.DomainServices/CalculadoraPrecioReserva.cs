using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Strategies;

namespace MontevideoALaCarta.DomainServices
{
    public class CalculadoraPrecioReserva
    {
        private readonly List<IReglaPrecio> _reglas;

        public IReadOnlyCollection<IReglaPrecio> Reglas => _reglas;

        public CalculadoraPrecioReserva(IEnumerable<IReglaPrecio>? reglas = null)
        {
            _reglas = reglas?.ToList() ?? new List<IReglaPrecio>();
        }

        public void AgregarRegla(IReglaPrecio regla)
        {
            if (regla is null)
                throw new ExcepcionDeDominio("La regla de precio no puede ser nula.");

            _reglas.Add(regla);
        }

        public void QuitarRegla(IReglaPrecio regla)
        {
            _reglas.Remove(regla);
        }

        public decimal CalcularMontoFinal(Reserva reserva, Cliente cliente, Mesa mesa)
        {
            if (reserva is null || cliente is null || mesa is null)
                throw new ExcepcionDeDominio("Reserva, cliente y mesa son obligatorios para calcular el precio.");

            decimal monto = mesa.CalcularTarifaBase(reserva.DuracionHoras);

            foreach (var regla in _reglas)
            {
                monto = regla.AplicarAjuste(monto, reserva, cliente, mesa);
            }

            if (monto < 0) monto = 0m;

            return Math.Round(monto, 2, MidpointRounding.AwayFromZero);
        }
    }
}