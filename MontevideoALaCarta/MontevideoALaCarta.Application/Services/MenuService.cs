using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Services
{
    public class MenuService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MenuService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<IReadOnlyList<ProductoMenuDto>> Listar(int restauranteId, bool soloDisponibles = true)
        {
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(restauranteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", restauranteId);
            if (!restaurante.Activo)
                throw new ExcepcionDeDominio("El restaurante no está disponible.");
            return (await _unitOfWork.ProductoMenuRepository.ListarPorRestaurante(restauranteId, soloDisponibles))
                .Select(Mapear).ToList();
        }

        public async Task<ProductoMenuDto> Crear(CrearProductoMenuDto dto)
        {
            var restaurante = await _unitOfWork.RestauranteRepository.ObtenerPorId(dto.RestauranteId)
                ?? throw new ExcepcionEntidadNoEncontrada("Restaurante", dto.RestauranteId);
            var producto = new ProductoMenu(restaurante, dto.Nombre, dto.Categoria, dto.Descripcion, dto.Precio);
            await _unitOfWork.ProductoMenuRepository.Guardar(producto);
            await _unitOfWork.Commit();
            return Mapear(producto);
        }

        public async Task CambiarDisponibilidad(int id, bool disponible)
        {
            var producto = await _unitOfWork.ProductoMenuRepository.ObtenerPorId(id)
                ?? throw new ExcepcionEntidadNoEncontrada("Producto de menú", id);
            producto.CambiarDisponibilidad(disponible);
            await _unitOfWork.Commit();
        }

        private static ProductoMenuDto Mapear(ProductoMenu producto) => new()
        {
            Id = producto.Id,
            RestauranteId = producto.RestauranteId,
            Nombre = producto.Nombre,
            Categoria = producto.Categoria,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Disponible = producto.Disponible
        };
    }
}
