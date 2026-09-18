using Godzilla.Application.DTOs.Usuario;
using Godzilla.Application.Interfaces;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Exceptions;
using Godzilla.Domain.Account;
using System.Security.Cryptography;
using System.Text;
using Godzilla.Domain.Enums;
using UsuarioEntity = Godzilla.Domain.Entities.Usuario;

namespace Godzilla.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IAuthenticate _authenticate;

        public UsuarioService(IUsuarioRepository usuarioRepository, IAuthenticate authenticate)
        {
            this._usuarioRepository = usuarioRepository;
            this._authenticate      = authenticate;
        }

        public async Task<UsuarioGetDto?> GetByIdAsync(Guid id)
        {
            var usuario = await this._usuarioRepository.GetByIdAsync(id);

            if(usuario is null) return null;

            return Converter(usuario);
        }

        public async Task<IEnumerable<UsuarioGetDto>> GetAllAsync(int pagina = 1)
        {
            var usuarios = await this._usuarioRepository.GetAllAsync(pagina);

            return usuarios.Select(Converter);
        }

        public async Task<UsuarioGetDto> AddAsync(UsuarioPostDto usuarioPostDto, PermissaoUsuario? perfilSolicitante)
        {
            var ehAdministrador = perfilSolicitante == PermissaoUsuario.Admin;

            if(usuarioPostDto.Perfil == PermissaoUsuario.Admin && !ehAdministrador)
                throw new RegraNegocioException("Apenas administradores podem criar usuários com perfil Admin.", 401);

            if(string.IsNullOrWhiteSpace(usuarioPostDto.Senha))
                throw new RegraNegocioException("Senha é obrigatória.", 400);

            var email = NormalizarEmail(usuarioPostDto.Email);

            var emailEmUso = await this._usuarioRepository.GetByEmailAsync(email);

            if(emailEmUso is not null)
                throw new RegraNegocioException("E-mail já cadastrado.", 409);

            using var hmac = new HMACSHA512();

            var usuarioNovo = new UsuarioEntity
            {
                Nome   = usuarioPostDto.Nome,
                Email  = email,
                Perfil = ehAdministrador ? usuarioPostDto.Perfil : PermissaoUsuario.Comum,
                PasswordHash  = hmac.ComputeHash(Encoding.UTF8.GetBytes(usuarioPostDto.Senha)),
                PasswordSalt  = hmac.Key
            };

            var usuario = await this._usuarioRepository.AddAsync(usuarioNovo);

            return Converter(usuario);
        }

        public async Task<LoginGetDto> AutenticarAsync(LoginDto loginDto)
        {
            var usuario = await this._usuarioRepository.GetByEmailAsync(NormalizarEmail(loginDto.Email));

            if(usuario is null || !SenhaConfere(loginDto.Senha, usuario.PasswordHash, usuario.PasswordSalt))
                throw new RegraNegocioException("E-mail ou senha inválidos.", 401);

            return new LoginGetDto
            {
                Token   = this._authenticate.GenerateToken(usuario.UsuarioId, usuario.Email ?? string.Empty, usuario.Perfil),
                Usuario = Converter(usuario)
            };
        }

        public async Task<UsuarioGetDto?> UpdateAsync(UsuarioPutDto usuarioPutDto, Guid solicitanteId, PermissaoUsuario perfilSolicitante)
        {
            var ehAdministrador = perfilSolicitante == PermissaoUsuario.Admin;

            if(!ehAdministrador && solicitanteId != usuarioPutDto.UsuarioId)
                throw new RegraNegocioException("Usuário só pode alterar a própria conta.", 401);

            var usuario = await this._usuarioRepository.GetByIdAsync(usuarioPutDto.UsuarioId);

            if(usuario is null) return null;

            if(usuarioPutDto.Perfil != usuario.Perfil && !ehAdministrador)
                throw new RegraNegocioException("Apenas administradores podem alterar o perfil de um usuário.", 401);

            var email = NormalizarEmail(usuarioPutDto.Email);

            if(email != usuario.Email)
            {
                var emailEmUso = await this._usuarioRepository.GetByEmailAsync(email);

                if(emailEmUso is not null)
                    throw new RegraNegocioException("E-mail já cadastrado.", 409);
            }

            usuario.Nome  = usuarioPutDto.Nome;
            usuario.Email = email;

            if(ehAdministrador)
                usuario.Perfil = usuarioPutDto.Perfil;

            var usuarioAtt = await this._usuarioRepository.UpdateAsync(usuario);

            return Converter(usuarioAtt);
        }

        public async Task<UsuarioGetDto?> DeleteAsync(Guid id, Guid solicitanteId, PermissaoUsuario perfilSolicitante)
        {
            if(perfilSolicitante != PermissaoUsuario.Admin && solicitanteId != id)
                throw new RegraNegocioException("Usuário só pode excluir a própria conta.", 401);

            var usuario = await this._usuarioRepository.DeleteAsync(id);

            if(usuario is null) return null;

            return Converter(usuario);
        }

        private static string NormalizarEmail(string? email)
        {
            return (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        private static bool SenhaConfere(string senha, byte[] passwordHash, byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512(passwordSalt);

            var hashCalculado = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));

            return CryptographicOperations.FixedTimeEquals(hashCalculado, passwordHash);
        }

        private static UsuarioGetDto Converter(UsuarioEntity usuario)
        {
            return new UsuarioGetDto
            {
                UsuarioId = usuario.UsuarioId,
                Nome      = usuario.Nome,
                Email     = usuario.Email,
                Perfil    = usuario.Perfil
            };
        }
    }
}
