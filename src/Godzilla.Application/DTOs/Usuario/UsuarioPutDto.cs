
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;

namespace Godzilla.Application.DTOs.Usuario
{
    public class UsuarioPutDto
    {
        [Required(ErrorMessage = "Id do usuário é obrigatório.")]
        public Guid UsuarioId {get; set;}
        
        [Required(ErrorMessage = "Nome é obrigatório.")]
        public string? Nome {get; set;}
        [Required(ErrorMessage = "Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email não atende um formato padrão. EX: fulano@email.com")]
        public string? Email {get; set;}
        
        public PermissaoUsuario Perfil {get; set;} = PermissaoUsuario.Comum;
    }
}