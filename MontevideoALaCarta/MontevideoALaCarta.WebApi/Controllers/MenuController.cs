using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Application.Services;
using MontevideoALaCarta.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MontevideoALaCarta.WebApi.Controllers
{
    [ApiController]
    [Route("api/restaurantes/{restauranteId:int}/menu")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService) => _menuService = menuService;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<ProductoMenuDto>>> Listar(
            int restauranteId,
            [FromQuery] bool soloDisponibles = true)
        {
            if (!soloDisponibles && !User.IsInRole(nameof(RolUsuario.Administrador)))
                return Forbid();

            return Ok(await _menuService.Listar(restauranteId, soloDisponibles));
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<ProductoMenuDto>> Crear(int restauranteId, [FromBody] CrearProductoMenuDto dto)
        {
            if (dto.RestauranteId != restauranteId)
                return BadRequest("El restaurante de la ruta y del producto deben coincidir.");

            var creado = await _menuService.Crear(dto);
            return CreatedAtAction(nameof(Listar), new { restauranteId }, creado);
        }

        [HttpPatch("/api/menu/productos/{id:int}/disponibilidad")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarDisponibilidad(int id, [FromQuery] bool disponible)
        {
            await _menuService.CambiarDisponibilidad(id, disponible);
            return NoContent();
        }
    }
}
