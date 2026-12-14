using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.Dtos
{
    public class RegistrarUsuarioDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public RolUsuario Rol { get; set; }
        public int? ClienteId { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class AuthRespuestaDto
    {
        public string Token { get; set; } = null!;
        public string Email { get; set; } = null!;
        public RolUsuario Rol { get; set; }
        public int? ClienteId { get; set; }
    }
}