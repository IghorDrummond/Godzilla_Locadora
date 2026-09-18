using System.ComponentModel.DataAnnotations;

namespace Godzilla.Application.DTOs.Usuario
{
    public class LoginGetDto
    {
        public string Token {get; set;} = string.Empty;
        public UsuarioGetDto? Usuario {get; set;}
    }
}
