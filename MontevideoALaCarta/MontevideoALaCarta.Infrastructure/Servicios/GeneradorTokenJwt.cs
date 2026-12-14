using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MontevideoALaCarta.Infrastructure.Servicios
{
    public class GeneradorTokenJwt : IGeneradorTokenJwt
    {
        private readonly IConfiguration _config;

        public GeneradorTokenJwt(IConfiguration config)
        {
            _config = config;
        }

        public string GenerarToken(Usuario usuario)
        {
            var claveSecreta = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("No está configurada la clave 'Jwt:Key'.");
            var issuer = _config["Jwt:Issuer"] ?? "MontevideoALaCartaApi";
            var audience = _config["Jwt:Audience"] ?? "MontevideoALaCartaClientes";

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Rol.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (usuario.ClienteId.HasValue)
            {
                claims.Add(new Claim("clienteId", usuario.ClienteId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(4),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}