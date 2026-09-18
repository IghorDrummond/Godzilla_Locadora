
using System.ComponentModel.DataAnnotations;

namespace Godzilla.Application.DTOs.Locacao
{
    public class LocacaoPostDto
    {
        [Required(ErrorMessage = "Id do usuário é obrigatório.")]
        public Guid UsuarioId {get; set;}
        [Required(ErrorMessage = "Id do filme é obrigatório.")]
        public Guid FilmeId   {get; set;}
        public DateTime DataAluguel {get; set;} = DateTime.UtcNow;
    }
}