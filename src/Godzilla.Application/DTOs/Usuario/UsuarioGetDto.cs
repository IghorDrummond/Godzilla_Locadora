
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;

namespace Godzilla.Application.DTOs.Usuario
{
    public class UsuarioGetDto
    {
        public Guid UsuarioId {get; set;}
        public string? Nome {get; set;}
        public string? Email {get; set;}
        public PermissaoUsuario Perfil {get; set;} = PermissaoUsuario.Comum;
    }
}