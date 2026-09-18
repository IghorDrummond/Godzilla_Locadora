using System.ComponentModel.DataAnnotations;

namespace Godzilla.Application.DTOs.Usuario
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email não atende um formato padrão. EX: fulano@email.com")]
        public string? Email {get; set;}

        [Required(ErrorMessage = "Senha é obrigatório ser informada.")]
        [DataType(DataType.Password)]
        public string? Senha {get; set;}
    }
}
