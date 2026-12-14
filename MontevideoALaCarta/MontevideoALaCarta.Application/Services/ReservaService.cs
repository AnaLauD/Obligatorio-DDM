using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Application.Dtos;
using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Application.Notificaciones;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.DomainServices;

namespace MontevideoALaCarta.Application.Services
{
    public class ReservaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CalculadoraPrecioReserva _calculadoraPrecio;
        private readonly PublicadorEventosReserva _publicadorEventos;
        private readonly IRelojSistema _reloj;

        public ReservaService(
            IUnitOfWork unitOfWork,
            CalculadoraPrecioReserva calculadoraPrecio,
            PublicadorEventosReserva publicadorEventos,
            IRelojSistema reloj)
        {
            _unitOfWork = unitOfWork;
            _calculadoraPrecio = calculadoraPrecio;
            _publicadorEventos = publicadorEventos;
            _reloj = reloj;
        }

        public async Task<ReservaDto> CrearReserva(CrearReservaDto dto)
        {
            var ahoraUtc = _reloj.UtcNow;

            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(dto.ClienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", dto.ClienteId);

            var mesa = await _unitOfWork.MesaRepository.ObtenerConJerarquiaYReservas(dto.MesaId, dto.Fecha)
                ?? throw new ExcepcionEntidadNoEncontrada("Mesa", dto.MesaId);
            if (mesa.RestauranteId.HasValue)
            {
                var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(mesa.RestauranteId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", mesa.RestauranteId.Value);
                if (!restaurante.Activo)
                    throw new ExcepcionDeDominio("No se pueden reservar mesas de un restaurante inactivo.");
            }

            var reserva = new Reserva(cliente, mesa, dto.Fecha, dto.HoraInicio, dto.DuracionHoras, ahoraUtc);

            decimal montoFinal = _calculadoraPrecio.CalcularMontoFinal(reserva, cliente, mesa);
            reserva.AsignarMontoTotal(montoFinal);

            await _unitOfWork.ReservaRepository.Guardar(reserva);
            await _unitOfWork.Commit();

            await _publicadorEventos.Notificar(ConstruirEvento(reserva, cliente, mesa, "Creada"));

            return MapearADto(reserva, cliente.Nombre, mesa.Nombre);
        }

        public async Task<ReservaDto> ConfirmarPago(int reservaId)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            try
            {
                reserva.ConfirmarPago(ahoraUtc);
            }
            catch (ExcepcionDeDominio)
            {
                // Si venció al intentar confirmar, persistimos el cambio a Vencida antes de propagar el error
                await _unitOfWork.Commit();
                throw;
            }

            await _unitOfWork.Commit();
            await _publicadorEventos.Notificar(ConstruirEvento(reserva, reserva.Cliente, reserva.Mesa, "Confirmada"));

            return MapearADto(reserva, reserva.Cliente.Nombre, reserva.Mesa.Nombre);
        }

        public async Task<ReservaDto> CancelarReserva(int reservaId, decimal porcentajeReintegroMenos24Hs = 50m)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            reserva.Cancelar(porcentajeReintegroMenos24Hs, ahoraUtc);

            await _unitOfWork.Commit();
            await _publicadorEventos.Notificar(ConstruirEvento(reserva, reserva.Cliente, reserva.Mesa, "Cancelada"));

            return MapearADto(reserva, reserva.Cliente.Nombre, reserva.Mesa.Nombre);
        }

        public async Task<ReservaDto> FinalizarReserva(int reservaId)
        {
            var ahoraUtc = _reloj.UtcNow;

            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(reservaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", reservaId);

            reserva.Finalizar(ahoraUtc);
            await _unitOfWork.Commit();

            return MapearADto(reserva, reserva.Cliente.Nombre, reserva.Mesa.Nombre);
        }

        public async Task<ReservaDto> ObtenerPorId(int id)
        {
            var reserva = await _unitOfWork.ReservaRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Reserva", id);

            return MapearADto(reserva, reserva.Cliente.Nombre, reserva.Mesa.Nombre);
        }

        public async Task<PaginadoDto<ReservaDto>> ListarPorClientePaginado(int clienteId, int pagina = 1, int tamanioPagina = 10)
        {
            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(clienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", clienteId);

            var (items, total) = await _unitOfWork.ReservaRepository.ObtenerPorClientePaginado(clienteId, pagina, tamanioPagina);

            return new PaginadoDto<ReservaDto>
            {
                Items = items.Select(r => MapearADto(r, cliente.Nombre, r.Mesa?.Nombre ?? string.Empty)).ToList(),
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        private static EventoReserva ConstruirEvento(Reserva r, Cliente s, Mesa e, string tipoEvento) => new()
        {
            ReservaId = r.Id,
            ClienteNombre = s.Nombre,
            ClienteEmail = s.Email,
            MesaNombre = e.Nombre,
            Fecha = r.Fecha,
            HoraInicio = r.HoraInicio,
            DuracionHoras = r.DuracionHoras,
            EstadoActual = r.Estado,
            MontoTotal = r.MontoTotal,
            MontoReintegrado = r.MontoReintegrado,
            TipoEvento = tipoEvento
        };

        private static ReservaDto MapearADto(Reserva r, string clienteNombre, string mesaNombre) => new()
        {
            Id = r.Id,
            Fecha = r.Fecha,
            HoraInicio = r.HoraInicio,
            DuracionHoras = r.DuracionHoras,
            MontoTotal = r.MontoTotal,
            MontoReintegrado = r.MontoReintegrado,
            Estado = r.Estado,
            ClienteId = r.ClienteId,
            ClienteNombre = clienteNombre,
            MesaId = r.MesaId,
            MesaNombre = mesaNombre
        };
    }
}