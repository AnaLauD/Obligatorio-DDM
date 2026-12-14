using MontevideoALaCarta.Application.Dtos;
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
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<PaginadoDto<ClienteDto>>> Listar(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanioPagina = 10)
        {
            return Ok(await _clienteService.ListarPaginado(pagina, tamanioPagina));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClienteDto>> ObtenerPorId(int id)
        {
            if (!PuedeAccederACliente(id))
                return Forbid();

            return Ok(await _clienteService.ObtenerPorId(id));
        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<ClienteDto>> Registrar([FromBody] CrearClienteDto dto)
        {
            var creado = await _clienteService.RegistrarCliente(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpPatch("{id:int}/categoria")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarCategoria(int id, [FromQuery] TipoCategoriaCliente categoria)
        {
            await _clienteService.CambiarCategoria(id, categoria);
            return NoContent();
        }

        [HttpPatch("{id:int}/bloqueado")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<IActionResult> CambiarEstadoBloqueado(int id, [FromQuery] bool esBloqueado)
        {
            await _clienteService.CambiarEstadoBloqueado(id, esBloqueado);
            return NoContent();
        }

        private bool PuedeAccederACliente(int clienteIdObjetivo)
        {
            if (User.IsInRole(nameof(RolUsuario.Administrador)))
                return true;

            var claimClienteId = User.FindFirst("clienteId")?.Value;
            return int.TryParse(claimClienteId, out int clienteIdToken) && clienteIdToken == clienteIdObjetivo;
        }
    }
}