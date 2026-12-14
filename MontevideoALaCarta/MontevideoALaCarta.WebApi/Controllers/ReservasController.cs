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
    public class ReservasController : ControllerBase
    {
        private readonly ReservaService _reservaService;

        public ReservasController(ReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReservaDto>> ObtenerPorId(int id)
        {
            var reserva = await _reservaService.ObtenerPorId(id);

            if (!PuedeAccederACliente(reserva.ClienteId))
                return Forbid();

            return Ok(reserva);
        }

        [HttpGet("cliente/{clienteId:int}")]
        public async Task<ActionResult<PaginadoDto<ReservaDto>>> ListarPorCliente(
            int clienteId,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanioPagina = 10)
        {
            if (!PuedeAccederACliente(clienteId))
                return Forbid();

            return Ok(await _reservaService.ListarPorClientePaginado(clienteId, pagina, tamanioPagina));
        }

        [HttpPost]
        public async Task<ActionResult<ReservaDto>> Crear([FromBody] CrearReservaDto dto)
        {
            if (!PuedeAccederACliente(dto.ClienteId))
                return Forbid();

            var creada = await _reservaService.CrearReserva(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
        }

        [HttpPatch("{id:int}/confirmar-pago")]
        public async Task<ActionResult<ReservaDto>> ConfirmarPago(int id)
        {
            var reserva = await _reservaService.ObtenerPorId(id);
            if (!PuedeAccederACliente(reserva.ClienteId))
                return Forbid();

            return Ok(await _reservaService.ConfirmarPago(id));
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<ActionResult<ReservaDto>> Cancelar(int id, [FromBody] CancelarReservaDto? dto = null)
        {
            var reserva = await _reservaService.ObtenerPorId(id);

            if (!PuedeAccederACliente(reserva.ClienteId))
                return Forbid();

            var porcentaje = dto?.PorcentajeReintegroMenos24Hs ?? 50m;
            return Ok(await _reservaService.CancelarReserva(id, porcentaje));
        }

        [HttpPatch("{id:int}/finalizar")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<ReservaDto>> Finalizar(int id)
        {
            return Ok(await _reservaService.FinalizarReserva(id));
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