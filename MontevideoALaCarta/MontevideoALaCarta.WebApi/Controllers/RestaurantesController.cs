using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Application.Services;
using MontevideoALaCarta.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MontevideoALaCarta.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantesController : ControllerBase
    {
        private readonly RestauranteService _restauranteService;

        public RestaurantesController(RestauranteService restauranteService) => _restauranteService = restauranteService;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<RestauranteDto>>> Listar([FromQuery] bool soloActivos = true)
        {
            if (!soloActivos && !User.IsInRole(nameof(RolUsuario.Administrador)))
                return Forbid();

            return Ok(await _restauranteService.Listar(soloActivos));
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<RestauranteDto>> ObtenerPorId(int id) =>
            Ok(await _restauranteService.ObtenerPorId(id));

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<RestauranteDto>> Crear([FromBody] CrearRestauranteDto dto)
        {
            var creado = await _restauranteService.Crear(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            await _restauranteService.CambiarEstado(id, activo);
            return NoContent();
        }
    }
}
