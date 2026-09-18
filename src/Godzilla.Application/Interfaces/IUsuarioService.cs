using Godzilla.Application.DTOs.Usuario;
using Godzilla.Domain.Enums;

namespace Godzilla.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioGetDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<UsuarioGetDto>> GetAllAsync(int pagina = 1);
        Task<UsuarioGetDto> AddAsync(UsuarioPostDto usuarioPostDto, PermissaoUsuario? perfilSolicitante);
        Task<LoginGetDto> AutenticarAsync(LoginDto loginDto);
        Task<UsuarioGetDto?> UpdateAsync(UsuarioPutDto usuarioPutDto, Guid solicitanteId, PermissaoUsuario perfilSolicitante);
        Task<UsuarioGetDto?> DeleteAsync(Guid id, Guid solicitanteId, PermissaoUsuario perfilSolicitante);
    }
}
