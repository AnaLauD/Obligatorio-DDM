using MontevideoALaCarta.Application.Dtos;
using MontevideoALaCarta.Application.Services;
using MontevideoALaCarta.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MontevideoALaCarta.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthRespuestaDto>> Login([FromBody] LoginDto dto)
        {
            var respuesta = await _authService.Login(dto);
            return Ok(respuesta);
        }

        [HttpPost("registrar")]
        [Authorize(Roles = nameof(RolUsuario.Administrador))]
        public async Task<ActionResult<AuthRespuestaDto>> Registrar([FromBody] RegistrarUsuarioDto dto)
        {
            var respuesta = await _authService.Registrar(dto);
            return Ok(respuesta);
        }
    }
}