using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Application.Dtos;
using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Application.Notificaciones;
using MontevideoALaCarta.Application.Services;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.DomainServices;
using Moq;

namespace MontevideoALaCarta.Tests.Aplicacion
{
    public class ReservaServiceTests
    {
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IMesaRepository> _mesaRepoMock = new();
        private readonly Mock<IReservaRepository> _reservaRepoMock = new();
        private readonly Mock<IRelojSistema> _relojMock = new();
        private readonly Mock<IObservadorReserva> _observadorMock = new();
        private readonly ReservaService _service;

        private static readonly DateTime AhoraUtc = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime Manana = new(2026, 12, 11, 0, 0, 0);

        public ReservaServiceTests()
        {
            _uowMock.Setup(u => u.ClienteRepository).Returns(_clienteRepoMock.Object);
            _uowMock.Setup(u => u.MesaRepository).Returns(_mesaRepoMock.Object);
            _uowMock.Setup(u => u.ReservaRepository).Returns(_reservaRepoMock.Object);
            _uowMock.Setup(u => u.Commit()).ReturnsAsync(1);
            _relojMock.Setup(r => r.UtcNow).Returns(AhoraUtc);

            var calculadora = new CalculadoraPrecioReserva();
            var publicador = new PublicadorEventosReserva(new[] { _observadorMock.Object });

            _service = new ReservaService(_uowMock.Object, calculadora, publicador, _relojMock.Object);
        }

        [Fact]
        public async Task CrearReserva_FlujoValido_GuardaHaceCommitYNotifica()
        {
            var cliente = new Cliente("Martín Cáceres", "martin@test.com");
            var mesa = new Mesa("Mesa Comedor 5", 10, 1500m);

            _clienteRepoMock.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(cliente);
            _mesaRepoMock.Setup(r => r.ObtenerConJerarquiaYReservas(2, Manana)).ReturnsAsync(mesa);

            var dto = new CrearReservaDto
            {
                ClienteId = 1,
                MesaId = 2,
                Fecha = Manana,
                HoraInicio = new TimeSpan(18, 0, 0),
                DuracionHoras = 2
            };

            var resultado = await _service.CrearReserva(dto);

            Assert.Equal(3000m, resultado.MontoTotal);
            Assert.Equal(EstadoReserva.PendientePago, resultado.Estado);
            _reservaRepoMock.Verify(r => r.Guardar(It.IsAny<Reserva>()), Times.Once);
            _uowMock.Verify(u => u.Commit(), Times.Once);
            _observadorMock.Verify(o => o.Actualizar(It.Is<EventoReserva>(e => e.TipoEvento == "Creada")), Times.Once);
        }

        [Fact]
        public async Task CrearReserva_ClienteInexistente_LanzaNotFoundYNoHaceCommit()
        {
            _clienteRepoMock.Setup(r => r.ObtenerPorId(99)).ReturnsAsync((Cliente?)null);

            var dto = new CrearReservaDto
            {
                ClienteId = 99,
                MesaId = 1,
                Fecha = Manana,
                HoraInicio = new TimeSpan(18, 0, 0),
                DuracionHoras = 1
            };

            await Assert.ThrowsAsync<ExcepcionEntidadNoEncontrada>(() => _service.CrearReserva(dto));
            _uowMock.Verify(u => u.Commit(), Times.Never);
        }

        [Fact]
        public async Task ConfirmarPago_SiVencioElPlazo_PersisteEstadoVencidaAntesDeRelanzarExcepcion()
        {
            var cliente = new Cliente("Elena Rodríguez", "elena@test.com");
            var mesa = new Mesa("Mesa del patio", 4, 1200m);
            var reserva = new Reserva(cliente, mesa, Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc);

            _reservaRepoMock.Setup(r => r.ObtenerPorId(10)).ReturnsAsync(reserva);
            // Avanzamos el reloj 45 minutos (supera los 30 min de tolerancia)
            _relojMock.Setup(r => r.UtcNow).Returns(AhoraUtc.AddMinutes(45));

            await Assert.ThrowsAsync<ExcepcionDeDominio>(() => _service.ConfirmarPago(10));

            Assert.Equal(EstadoReserva.Vencida, reserva.Estado);
            _uowMock.Verify(u => u.Commit(), Times.Once);
            _observadorMock.Verify(o => o.Actualizar(It.IsAny<EventoReserva>()), Times.Never);
        }

        [Fact]
        public async Task CancelarReserva_Confirmada_CalculaReintegroHaceCommitYNotifica()
        {
            var cliente = new Cliente("Diego Fernández", "diego@test.com");
            var mesa = new Mesa("Mesa Comedor 5", 10, 2000m);
            var reserva = new Reserva(cliente, mesa, Manana, new TimeSpan(18, 0, 0), 1, AhoraUtc);
            reserva.AsignarMontoTotal(2000m);
            reserva.ConfirmarPago(AhoraUtc.AddMinutes(5));

            _reservaRepoMock.Setup(r => r.ObtenerPorId(5)).ReturnsAsync(reserva);
            _relojMock.Setup(r => r.UtcNow).Returns(AhoraUtc.AddMinutes(10));

            var dto = await _service.CancelarReserva(5, 50m);

            Assert.Equal(EstadoReserva.Cancelada, dto.Estado);
            Assert.Equal(2000m, dto.MontoReintegrado);
            _uowMock.Verify(u => u.Commit(), Times.Once);
            _observadorMock.Verify(o => o.Actualizar(It.Is<EventoReserva>(e => e.TipoEvento == "Cancelada")), Times.Once);
        }
    }
}