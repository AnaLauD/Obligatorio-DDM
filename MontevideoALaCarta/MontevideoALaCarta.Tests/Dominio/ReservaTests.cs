using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Strategies;
using MontevideoALaCarta.DomainServices;
using Moq;

namespace MontevideoALaCarta.Tests.Dominio
{
    public class ReservaTests
    {
        // 12:00 UTC equivale a 09:00 en America/Montevideo (UTC-3)
        private static readonly DateTime AhoraUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime HoyLocal = new(2026, 12, 10, 0, 0, 0);
        private static readonly DateTime MananaLocal = new(2026, 12, 11, 0, 0, 0);

        [Fact]
        public void CrearReserva_ClienteBloqueado_LanzaExcepcionDeDominio()
        {
            var cliente = new Cliente("Ana Gómez", "ana@test.com");
            cliente.Bloquear();
            var mesa = new Mesa("Mesa del patio", 4, 1200m);

            Assert.Throws<ExcepcionDeDominio>(() =>
                new Reserva(cliente, mesa, MananaLocal, new TimeSpan(18, 0, 0), 1, AhoraUtc));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(4)]
        public void CrearReserva_DuracionFueraDeRango_LanzaExcepcionDeDominio(int duracion)
        {
            var cliente = new Cliente("Ana Gómez", "ana@test.com");
            var mesa = new Mesa("Mesa del patio", 4, 1200m);

            Assert.Throws<ExcepcionDeDominio>(() =>
                new Reserva(cliente, mesa, MananaLocal, new TimeSpan(18, 0, 0), duracion, AhoraUtc));
        }

        [Fact]
        public void CrearReserva_ConMenosDeDosHorasDeAnticipacion_LanzaExcepcionDeDominio()
        {
            var cliente = new Cliente("Ana Gómez", "ana@test.com");
            var mesa = new Mesa("Mesa del patio", 4, 1200m);

            // Ahora local es 09:00 -> 10:30 tiene solo 1h 30m de anticipación
            Assert.Throws<ExcepcionDeDominio>(() =>
                new Reserva(cliente, mesa, HoyLocal, new TimeSpan(10, 30, 0), 1, AhoraUtc));
        }

        [Fact]
        public void ConfirmarPago_DentroDeLos30Minutos_PasaAConfirmada_YLuegoDe30MinutosVence()
        {
            var cliente = new Cliente("Luis Suárez", "luis@test.com");
            var mesa = new Mesa("Mesa Comedor 5", 10, 2000m);

            var reserva1 = new Reserva(cliente, mesa, MananaLocal, new TimeSpan(18, 0, 0), 1, AhoraUtc);
            reserva1.ConfirmarPago(AhoraUtc.AddMinutes(29));
            Assert.Equal(EstadoReserva.Confirmada, reserva1.Estado);

            var reserva2 = new Reserva(cliente, mesa, MananaLocal, new TimeSpan(20, 0, 0), 1, AhoraUtc);
            Assert.Throws<ExcepcionDeDominio>(() => reserva2.ConfirmarPago(AhoraUtc.AddMinutes(31)));
            Assert.Equal(EstadoReserva.Vencida, reserva2.Estado);
            Assert.False(reserva2.EstaSuperpuesta(MananaLocal, new TimeSpan(20, 0, 0), 1, AhoraUtc.AddMinutes(31)));
        }

        [Fact]
        public void Cancelar_ConMasDe24HsReintegra100PorCiento_ConMenosDe24HsReintegraPorcentajeConfigurado()
        {
            var cliente = new Cliente("Carlos Tévez", "carlos@test.com", TipoCategoriaCliente.Premium);
            var mesa = new Mesa("Mesa Comedor 5", 10, 2000m);

            // Reserva para dentro de 33 horas (mañana a las 18:00 local, siendo ahora las 09:00 local)
            var reservaAnticipada = new Reserva(cliente, mesa, MananaLocal, new TimeSpan(18, 0, 0), 1, AhoraUtc);
            reservaAnticipada.AsignarMontoTotal(2000m);
            reservaAnticipada.ConfirmarPago(AhoraUtc.AddMinutes(5));

            var reintegroTotal = reservaAnticipada.Cancelar(50m, AhoraUtc.AddMinutes(10));
            Assert.Equal(2000m, reintegroTotal);
            Assert.Equal(EstadoReserva.Cancelada, reservaAnticipada.Estado);

            // Reserva para hoy a las 15:00 local (solo 6 horas de anticipación)
            var reservaCercana = new Reserva(cliente, mesa, HoyLocal, new TimeSpan(15, 0, 0), 1, AhoraUtc);
            reservaCercana.AsignarMontoTotal(2000m);
            reservaCercana.ConfirmarPago(AhoraUtc.AddMinutes(5));

            var reintegroParcial = reservaCercana.Cancelar(40m, AhoraUtc.AddMinutes(10));
            Assert.Equal(800m, reintegroParcial);
            Assert.Equal(EstadoReserva.Cancelada, reservaCercana.Estado);
        }

        [Fact]
        public void Finalizar_SoloPermiteCuandoEstaConfirmadaYPasoElHorarioDeFin()
        {
            var cliente = new Cliente("Diego Forlán", "diego@test.com");
            var mesa = new Mesa("Mesa del patio", 4, 1000m);
            var reserva = new Reserva(cliente, mesa, HoyLocal, new TimeSpan(12, 0, 0), 2, AhoraUtc);
            reserva.ConfirmarPago(AhoraUtc.AddMinutes(5));

            // A las 13:30 local (16:30 UTC) todavía está en curso (termina 14:00)
            Assert.Throws<ExcepcionDeDominio>(() => reserva.Finalizar(new DateTime(2026, 12, 10, 16, 30, 0, DateTimeKind.Utc)));

            // A las 14:05 local (17:05 UTC) ya terminó
            reserva.Finalizar(new DateTime(2026, 12, 10, 17, 5, 0, DateTimeKind.Utc));
            Assert.Equal(EstadoReserva.Finalizada, reserva.Estado);
            Assert.Throws<ExcepcionDeDominio>(() => reserva.Cancelar(50m, new DateTime(2026, 12, 10, 17, 10, 0, DateTimeKind.Utc)));
        }

        [Fact]
        public void CalculadoraPrecioReserva_AplicaReglasEncadenadasYRedondeaADosDecimales()
        {
            var cliente = new Cliente("Cliente Premium", "premium@test.com", TipoCategoriaCliente.Premium);
            var mesa = new Mesa("Mesa", 10, 1000m);
            var reserva = new Reserva(cliente, mesa, MananaLocal, new TimeSpan(19, 0, 0), 2, AhoraUtc);

            var reglaRecargo = new Mock<IReglaPrecio>();
            reglaRecargo.Setup(r => r.AplicarAjuste(It.IsAny<decimal>(), reserva, cliente, mesa))
                        .Returns<decimal, Reserva, Cliente, Mesa>((m, _, _, _) => m * 1.15m);

            var reglaDescuento = new Mock<IReglaPrecio>();
            reglaDescuento.Setup(r => r.AplicarAjuste(It.IsAny<decimal>(), reserva, cliente, mesa))
                          .Returns<decimal, Reserva, Cliente, Mesa>((m, _, _, _) => m - cliente.CalcularDescuentoCategoria(m));

            var calculadora = new CalculadoraPrecioReserva(new[] { reglaRecargo.Object, reglaDescuento.Object });

            var total = calculadora.CalcularMontoFinal(reserva, cliente, mesa);

            Assert.True(total > 0);
            Assert.Equal(Math.Round(total, 2), total);
        }
    }
}