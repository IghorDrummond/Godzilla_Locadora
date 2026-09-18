
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;

namespace Godzilla.Application.DTOs.Usuario
{
    public class UsuarioPostDto
    {
        [Required(ErrorMessage = "Nome é obrigatório.")]
        public string? Nome {get; set;}
        [Required(ErrorMessage = "Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email não atende um formato padrão. EX: fulano@email.com")]
        public string? Email {get; set;}

        [MinLength(1, ErrorMessage = "Senha precisa ser de 8 caracteres.")]
        [MaxLength(100, ErrorMessage = "Senha precisa ser no máximo 100 caracteres.")]
        [Required(ErrorMessage = "Senha é obrigatório ser informada.")]
        [DataType(DataType.Password)]
        public string? Senha {get; set;}
        
        public PermissaoUsuario Perfil {get; set;} = PermissaoUsuario.Comum;
    }
}