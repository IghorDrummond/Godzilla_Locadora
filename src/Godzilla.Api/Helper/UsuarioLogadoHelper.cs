using System.Security.Claims;
using Godzilla.Domain.Enums;

namespace Godzilla.Api.Helper
{
    public static class UsuarioLogadoHelper
    {
        public static Guid ObterId(ClaimsPrincipal principal)
        {
            return Guid.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id)
                ? id
                : Guid.Empty;
        }

        public static PermissaoUsuario ObterPerfil(ClaimsPrincipal principal)
        {
            return Enum.TryParse<PermissaoUsuario>(principal.FindFirst(ClaimTypes.Role)?.Value, out var perfil)
                ? perfil
                : PermissaoUsuario.Comum;
        }

        public static bool EstaAutenticado(ClaimsPrincipal principal)
        {
            return principal.Identity?.IsAuthenticated == true;
        }
    }
}
