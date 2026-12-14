using MontevideoALaCarta.Application.Dtos;
using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Services
{
    public class ClienteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClienteDto> RegistrarCliente(CrearClienteDto dto)
        {
            var existente = await _unitOfWork.ClienteRepository.ObtenerPorEmail(dto.Email);
            if (existente is not null)
                throw new ExcepcionDeDominio($"Ya existe un cliente registrado con el email '{dto.Email}'.");

            var cliente = new Cliente(dto.Nombre, dto.Email, dto.TipoCategoria);
            await _unitOfWork.ClienteRepository.Guardar(cliente);
            await _unitOfWork.Commit();

            return MapearADto(cliente);
        }

        public async Task CambiarCategoria(int clienteId, TipoCategoriaCliente nuevaCategoria)
        {
            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(clienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", clienteId);

            cliente.CambiarCategoria(nuevaCategoria);
            await _unitOfWork.Commit();
        }

        public async Task CambiarEstadoBloqueado(int clienteId, bool esBloqueado)
        {
            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(clienteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", clienteId);

            if (esBloqueado)
                cliente.Bloquear();
            else
                cliente.Desbloquear();

            await _unitOfWork.Commit();
        }

        public async Task<ClienteDto> ObtenerPorId(int id)
        {
            var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Cliente", id);

            return MapearADto(cliente);
        }

        public async Task<PaginadoDto<ClienteDto>> ListarPaginado(int pagina = 1, int tamanioPagina = 10)
        {
            var (items, total) = await _unitOfWork.ClienteRepository.ObtenerPaginado(pagina, tamanioPagina);

            return new PaginadoDto<ClienteDto>
            {
                Items = items.Select(MapearADto).ToList(),
                PaginaActual = pagina,
                TamanioPagina = tamanioPagina,
                TotalRegistros = total
            };
        }

        private static ClienteDto MapearADto(Cliente s) => new()
        {
            Id = s.Id,
            Nombre = s.Nombre,
            Email = s.Email,
            Bloqueado = s.Bloqueado,
            TipoCategoria = s.TipoCategoria
        };
    }
}