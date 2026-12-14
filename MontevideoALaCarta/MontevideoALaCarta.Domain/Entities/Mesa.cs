using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class Mesa
    {
        private readonly List<Mesa> _subMesas = new();
        private readonly List<Reserva> _reservas = new();

        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public int Capacidad { get; private set; }
        public bool Inactiva { get; private set; }
        public decimal ConsumoMinimoPorHora { get; private set; }
        public int? RestauranteId { get; private set; }

        public int? MesaPadreId { get; private set; }
        public Mesa? MesaPadre { get; private set; }

        public IReadOnlyCollection<Mesa> SubMesas => _subMesas;
        public IReadOnlyCollection<Reserva> Reservas => _reservas;

        private Mesa() { }

        public Mesa(string nombre, int capacidad, decimal consumoMinimoPorHora, int? restauranteId = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ExcepcionDeDominio("El nombre de la mesa es obligatorio.");
            if (capacidad <= 0)
                throw new ExcepcionDeDominio("La capacidad debe ser mayor que cero.");
            if (consumoMinimoPorHora <= 0)
                throw new ExcepcionDeDominio("El consumo mínimo por hora debe ser mayor que cero.");
            if (restauranteId.HasValue && restauranteId.Value <= 0)
                throw new ExcepcionDeDominio("El restaurante indicado no es válido.");

            Nombre = nombre.Trim();
            Capacidad = capacidad;
            ConsumoMinimoPorHora = consumoMinimoPorHora;
            RestauranteId = restauranteId;
            Inactiva = false;
        }

        public void PonerInactiva() => Inactiva = true;

        public void Habilitar() => Inactiva = false;

        public decimal CalcularTarifaBase(int duracionHoras)
        {
            if (duracionHoras <= 0)
                throw new ExcepcionDeDominio("La duración en horas debe ser mayor que cero.");

            return ConsumoMinimoPorHora * duracionHoras;
        }

        public bool EsCompuesta() => _subMesas.Any();

        public void AgregarSubMesa(Mesa subMesa)
        {
            if (subMesa is null)
                throw new ExcepcionDeDominio("La mesa que se quiere unir no puede ser nula.");
            if (RestauranteId.HasValue && subMesa.RestauranteId.HasValue &&
                RestauranteId.Value != subMesa.RestauranteId.Value)
                throw new ExcepcionDeDominio("Solo se pueden unir mesas del mismo restaurante.");
            if (ReferenceEquals(this, subMesa) || (Id != 0 && Id == subMesa.Id))
                throw new ExcepcionDeDominio("Una mesa no puede contenerse a sí misma.");
            if (EsAncestro(subMesa))
                throw new ExcepcionDeDominio("No se puede agregar una mesa antecesora como componente (ciclo detectado).");
            if (_subMesas.Any(s => s == subMesa || (s.Id != 0 && s.Id == subMesa.Id)))
                throw new ExcepcionDeDominio("La mesa ya pertenece a esta composición.");

            subMesa.AsignarPadre(this);
            _subMesas.Add(subMesa);
        }

        public void QuitarSubMesa(Mesa subMesa)
        {
            if (!_subMesas.Remove(subMesa))
                throw new ExcepcionDeDominio("La mesa indicada no es un componente de esta composición.");

            subMesa.QuitarPadre();
        }

        public bool EstaDisponible(DateTime fecha, TimeSpan horaInicio, int duracionHoras, DateTime fechaActualUtc)
        {
            if (EstaInactivaRecursivo())
                return false;

            if (_reservas.Any(r => r.EstaSuperpuesta(fecha, horaInicio, duracionHoras, fechaActualUtc)))
                return false;

            if (TieneAncestroReservado(fecha, horaInicio, duracionHoras, fechaActualUtc))
                return false;

            if (TieneDescendienteReservado(fecha, horaInicio, duracionHoras, fechaActualUtc))
                return false;

            return true;
        }

        private void AsignarPadre(Mesa padre)
        {
            MesaPadre = padre;
            MesaPadreId = padre.Id != 0 ? padre.Id : null;
        }

        private void QuitarPadre()
        {
            MesaPadre = null;
            MesaPadreId = null;
        }

        private bool EsAncestro(Mesa candidato)
        {
            var actual = MesaPadre;
            while (actual != null)
            {
                if (ReferenceEquals(actual, candidato) || (actual.Id != 0 && actual.Id == candidato.Id))
                    return true;
                actual = actual.MesaPadre;
            }
            return false;
        }

        private bool EstaInactivaRecursivo()
        {
            if (Inactiva) return true;
            return MesaPadre != null && MesaPadre.EstaInactivaRecursivo();
        }

        private bool TieneAncestroReservado(DateTime fecha, TimeSpan horaInicio, int duracionHoras, DateTime fechaActualUtc)
        {
            var actual = MesaPadre;
            while (actual != null)
            {
                if (actual.Reservas.Any(r => r.EstaSuperpuesta(fecha, horaInicio, duracionHoras, fechaActualUtc)))
                    return true;
                actual = actual.MesaPadre;
            }
            return false;
        }

        private bool TieneDescendienteReservado(DateTime fecha, TimeSpan horaInicio, int duracionHoras, DateTime fechaActualUtc)
        {
            foreach (var hijo in _subMesas)
            {
                if (hijo.Inactiva) continue;
                if (hijo.Reservas.Any(r => r.EstaSuperpuesta(fecha, horaInicio, duracionHoras, fechaActualUtc)))
                    return true;
                if (hijo.TieneDescendienteReservado(fecha, horaInicio, duracionHoras, fechaActualUtc))
                    return true;
            }
            return false;
        }
    }
}