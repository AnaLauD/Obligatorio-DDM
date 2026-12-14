using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;
using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.Services
{
    public class MesaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MesaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MesaDto> CrearMesa(CrearMesaDto dto)
        {
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(dto.RestauranteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", dto.RestauranteId);
            if (!restaurante.Activo)
                throw new ExcepcionDeDominio("No se pueden registrar mesas en un restaurante inactivo.");

            var mesa = new Mesa(dto.Nombre, dto.Capacidad, dto.ConsumoMinimoPorHora, restaurante.Id);

            if (dto.MesaPadreId.HasValue)
            {
                var padre = await _unitOfWork.MesaRepository.ObtenerPorId(dto.MesaPadreId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Mesa padre", dto.MesaPadreId.Value);

                if (padre.RestauranteId != restaurante.Id)
                    throw new ExcepcionDeDominio("La mesa compuesta y sus componentes deben pertenecer al mismo restaurante.");
                padre.AgregarSubMesa(mesa);
            }

            await _unitOfWork.MesaRepository.Guardar(mesa);
            await _unitOfWork.Commit();

            return MapearADto(mesa);
        }

        public async Task CambiarEstado(int id, bool inactiva)
        {
            var mesa = await _unitOfWork.MesaRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Mesa", id);

            if (inactiva)
                mesa.PonerInactiva();
            else
                mesa.Habilitar();

            await _unitOfWork.Commit();
        }

        public async Task<MesaDto> ObtenerPorId(int id)
        {
            var mesa = await _unitOfWork.MesaRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Mesa", id);

            return MapearADto(mesa);
        }

        public async Task<PaginadoDto<MesaDto>> ListarPaginado(
            int pagina,
            int tamanioPagina,
            string? nombre = null,
            bool? inactiva = null,
            int? restauranteId = null)
        {
            var (items, total) = await _unitOfWork.MesaRepository
                .ObtenerPaginado(pagina, tamanioPagina, nombre, inactiva, restauranteId);

            var dtos = items.Select(MapearADto).ToList();
            return new PaginadoDto<MesaDto>
            {
                Items = dtos,
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        public async Task<DisponibilidadMesaDto> ConsultarDisponibilidad(int mesaId, DateTime fecha)
        {
            var mesa = await _unitOfWork.MesaRepository.ObtenerPorId(mesaId)
                ?? throw new ExcepcionEntidadNoEncontrada("Mesa", mesaId);
            var restauranteInactivo = false;
            if (mesa.RestauranteId.HasValue)
            {
                var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(mesa.RestauranteId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", mesa.RestauranteId.Value);
                restauranteInactivo = !restaurante.Activo;
            }

            var fechaSoloDia = fecha.Date;

            // Reunir IDs de la mesa actual, su padre y sus componentes.
            var idsRelacionados = new HashSet<int> { mesa.Id };
            if (mesa.MesaPadreId.HasValue)
                idsRelacionados.Add(mesa.MesaPadreId.Value);
            foreach (var sub in mesa.SubMesas)
                idsRelacionados.Add(sub.Id);

            var reservasActivas = new List<Reserva>();
            foreach (var idRel in idsRelacionados)
            {
                var reservasDelMesa = await _unitOfWork.ReservaRepository
                    .ObtenerPorMesaYFecha(idRel, fechaSoloDia);
                reservasActivas.AddRange(reservasDelMesa.Where(r =>
    r.Estado == EstadoReserva.PendientePago || r.Estado == EstadoReserva.Confirmada));
            }

            var franjas = new List<FranjaHorariaDto>();

            // Horario de servicio: 08:00 a 23:00 (franjas de una hora).
            for (int hora = 8; hora < 23; hora++)
            {
                var inicio = TimeSpan.FromHours(hora);
                var fin = TimeSpan.FromHours(hora + 1);

                if (mesa.Inactiva || restauranteInactivo)
                {
                    franjas.Add(new FranjaHorariaDto(inicio, fin, false,
                        restauranteInactivo ? "Restaurante inactivo" : "Mesa inactiva"));
                    continue;
                }

                var ocupada = reservasActivas.Any(r =>
                {
                    var reservaFin = r.HoraInicio.Add(TimeSpan.FromHours(r.DuracionHoras));
                    return inicio < reservaFin && fin > r.HoraInicio;
                });

                franjas.Add(new FranjaHorariaDto(
                    inicio,
                    fin,
                    !ocupada,
                    ocupada ? "Reservado (mesa o composición asociada)" : null));
            }

            return new DisponibilidadMesaDto(
                mesa.Id,
                mesa.Nombre,
                fechaSoloDia,
                mesa.Inactiva || restauranteInactivo,
                franjas);
        }

        private static MesaDto MapearADto(Mesa e) => new()
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Capacidad = e.Capacidad,
            Inactiva = e.Inactiva,
            ConsumoMinimoPorHora = e.ConsumoMinimoPorHora,
            MesaPadreId = e.MesaPadreId,
            RestauranteId = e.RestauranteId,
            EsCompuesta = e.EsCompuesta(),
            SubMesasIds = e.SubMesas.Select(s => s.Id).ToList()
        };
    }
}