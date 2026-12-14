using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Services
{
    public class RestauranteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RestauranteService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IReadOnlyList<RestauranteDto>> Listar(bool soloActivos = true) =>
            (await _unitOfWork.RestauranteRepository.Listar(soloActivos)).Select(Mapear).ToList();

        public async Task<RestauranteDto> ObtenerPorId(int id)
        {
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", id);
            return Mapear(restaurante);
        }

        public async Task<RestauranteDto> Crear(CrearRestauranteDto dto)
        {
            var restaurante = new Restaurante(dto.Nombre, dto.TipoCocina, dto.Barrio, dto.Direccion);
            await _unitOfWork.RestauranteRepository.Guardar(restaurante);
            await _unitOfWork.Commit();
            return Mapear(restaurante);
        }

        public async Task CambiarEstado(int id, bool activo)
        {
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", id);
            restaurante.CambiarEstado(activo);
            await _unitOfWork.Commit();
        }

        private static RestauranteDto Mapear(Restaurante restaurante) => new()
        {
            Id = restaurante.Id,
            Nombre = restaurante.Nombre,
            TipoCocina = restaurante.TipoCocina,
            Barrio = restaurante.Barrio,
            Direccion = restaurante.Direccion,
            Activo = restaurante.Activo
        };
    }
}
