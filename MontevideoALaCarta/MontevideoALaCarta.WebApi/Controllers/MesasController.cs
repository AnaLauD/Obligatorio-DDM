using MontevideoALaCarta.Application.DTOs;
using MontevideoALaCarta.Application.Services;
using MontevideoALaCarta.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MontevideoALaCarta.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MesasController : ControllerBase
    {
        private readonly MesaService _mesaService;

        public MesasController(MesaService mesaService)
        {
            _mesaService = mesaService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginadoDto<MesaDto>>> Listar(
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanioPagina = 10,
    [FromQuery] string? nombre = null,
    [FromQuery] bool? inactiva = null,
    [FromQuery] int? restauranteId = null)
        {
            return Ok(await _mesaService.ListarPaginado(pagina, tamanioPagina, nombre, inactiva, restauranteId));
        }

        [HttpGet("{id:int}/disponibilidad")]
        public async Task<ActionResult<DisponibilidadMesaDto>> ConsultarDisponibilidad(
            int id,
            [FromQuery] DateTime fecha)
        {
            return Ok(await _mesaService.ConsultarDisponibilidad(id, fecha));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MesaDto>> ObtenerPorId(int id)
        {
            return Ok(await _mesaService.ObtenerPorId(id));
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<MesaDto>> Crear([FromBody] CrearMesaDto dto)
        {
            var creado = await _mesaService.CrearMesa(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool inactiva)
        {
            await _mesaService.CambiarEstado(id, inactiva);
            return NoContent();
        }
    }
}