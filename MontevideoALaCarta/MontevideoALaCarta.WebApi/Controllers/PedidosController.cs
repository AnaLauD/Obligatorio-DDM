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
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _pedidoService;

        public PedidosController(PedidoService pedidoService) => _pedidoService = pedidoService;

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<IReadOnlyList<PedidoDto>>> Listar([FromQuery] EstadoPedido? estado = null) =>
            Ok(await _pedidoService.ListarTodos(estado));

        [HttpPost]
        public async Task<ActionResult<PedidoDto>> Crear([FromBody] CrearPedidoDto dto)
        {
            if (!PuedeAccederACliente(dto.ClienteId))
                return Forbid();

            var creado = await _pedidoService.Crear(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id)
        {
            var pedido = await _pedidoService.ObtenerPorId(id);
            if (!PuedeAccederACliente(pedido.ClienteId))
                return Forbid();

            return Ok(pedido);
        }

        [HttpGet("cliente/{clienteId:int}")]
        public async Task<ActionResult<IReadOnlyList<PedidoDto>>> ListarPorCliente(int clienteId)
        {
            if (!PuedeAccederACliente(clienteId))
                return Forbid();

            return Ok(await _pedidoService.ListarPorCliente(clienteId));
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<PedidoDto>> CambiarEstado(int id, [FromBody] CambiarEstadoPedidoDto dto) =>
            Ok(await _pedidoService.CambiarEstado(id, dto.Estado));

        private bool PuedeAccederACliente(int clienteIdObjetivo)
        {
            if (User.IsInRole(nameof(RolUsuario.Administrador)))
                return true;

            var claimClienteId = User.FindFirst("clienteId")?.Value;
            return int.TryParse(claimClienteId, out var clienteIdToken) && clienteIdToken == clienteIdObjetivo;
        }
    }
}
