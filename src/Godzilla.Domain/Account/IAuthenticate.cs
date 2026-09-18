using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;

namespace Godzilla.Domain.Account
{
    public interface IAuthenticate
    {
        string GenerateToken(Guid id, string email, PermissaoUsuario perfil);
        //Task<Usuario> GetUsuarioById(Guid id);
    }
}