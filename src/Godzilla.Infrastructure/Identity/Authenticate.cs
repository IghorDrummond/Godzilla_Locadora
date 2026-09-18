using Godzilla.Domain.Account;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
using Godzilla.Domain.Enums;

namespace Godzilla.Infrastructure.Identity
{
    public class Authenticate : IAuthenticate
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public Authenticate(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            this._usuarioRepository = usuarioRepository;
            this._configuration = configuration;
        }
        
        public string GenerateToken(Guid id, string email, PermissaoUsuario perfil)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email.ToLower()),
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Role, perfil.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var primaryKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(this._configuration["Jwt:SecretKey"])
            );

            var credentials = new SigningCredentials(primaryKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: this._configuration["Jwt:Issuer"],
                audience: this._configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /*public async Task<Usuario> GetUsuarioById(Guid id)
        {

        }*/
    }
}