using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Tests.Dominio
{
    public class MesaTests
    {
        private static readonly DateTime AhoraUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime Manana = new(2026, 12, 11, 0, 0, 0);

        [Theory]
        [InlineData("", 10, 1000)]
        [InlineData("   ", 10, 1000)]
        [InlineData("Mesa 1", 0, 1000)]
        [InlineData("Mesa 1", -5, 1000)]
        [InlineData("Mesa 1", 10, 0)]
        [InlineData("Mesa 1", 10, -100)]
        public void CrearMesa_ConDatosInvalidos_LanzaExcepcionDeDominio(string nombre, int capacidad, decimal precio)
        {
            Assert.Throws<ExcepcionDeDominio>(() => new Mesa(nombre, capacidad, precio));
        }

        [Fact]
        public void CalcularTarifaBase_MultiplicaPrecioPorDuracion()
        {
            var mesa = new Mesa("Mesa Comedor 5", 10, 1500m);

            var tarifa = mesa.CalcularTarifaBase(2);

            Assert.Equal(3000m, tarifa);
        }

        [Fact]
        public void AgregarSubMesa_NoPermiteCiclosNiDuplicadosNiAutoContencion()
        {
            var mesa11 = new Mesa("Mesa Comedor 11", 22, 4000m);
            var mesa7A = new Mesa("Mesa Comedor 7 A", 14, 2200m);
            var mesa5 = new Mesa("Mesa Comedor 5", 10, 1500m);

            mesa11.AgregarSubMesa(mesa7A);
            mesa7A.AgregarSubMesa(mesa5);

            Assert.True(mesa11.EsCompuesta());
            Assert.Throws<ExcepcionDeDominio>(() => mesa11.AgregarSubMesa(mesa11));
            Assert.Throws<ExcepcionDeDominio>(() => mesa11.AgregarSubMesa(mesa7A));
            Assert.Throws<ExcepcionDeDominio>(() => mesa5.AgregarSubMesa(mesa11));
        }

        [Fact]
        public void EstaDisponible_SiPadreEstaInactiva_SubMesaTampocoDisponible()
        {
            var mesa11 = new Mesa("Mesa Comedor 11", 22, 4000m);
            var mesa7A = new Mesa("Mesa Comedor 7 A", 14, 2200m);
            mesa11.AgregarSubMesa(mesa7A);

            mesa11.PonerInactiva();

            Assert.False(mesa11.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));
            Assert.False(mesa7A.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));

            mesa11.Habilitar();
            Assert.True(mesa7A.EstaDisponible(Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc));
        }

        [Fact]
        public void EstaDisponible_ReservaEnPadreBloqueaSubMesas_YReservaEnSubMesaBloqueaPadrePeroNoHermano()
        {
            var mesa11 = new Mesa("Mesa Comedor 11", 22, 4000m);
            var mesa7A = new Mesa("Mesa Comedor 7 A", 14, 2200m);
            var mesa7B = new Mesa("Mesa Comedor 7 B", 14, 2200m);
            mesa11.AgregarSubMesa(mesa7A);
            mesa11.AgregarSubMesa(mesa7B);

            var cliente = new Cliente("Juan Pérez", "juan@test.com");
            var franja = new TimeSpan(19, 0, 0);

            // Una reserva de una mesa componente también ocupa la composición completa.
            var reserva7A = new Reserva(cliente, mesa7A, Manana, franja, 1, AhoraUtc);
            // Simulamos que el repositorio cargó las reservas de la mesa componente.
            var campoReservas = typeof(Mesa).GetField("_reservas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            ((List<Reserva>)campoReservas.GetValue(mesa7A)!).Add(reserva7A);

            Assert.False(mesa7A.EstaDisponible(Manana, franja, 1, AhoraUtc));
            Assert.False(mesa11.EstaDisponible(Manana, franja, 1, AhoraUtc));
            Assert.True(mesa7B.EstaDisponible(Manana, franja, 1, AhoraUtc));
        }
    }
}