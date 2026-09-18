
using System.ComponentModel.DataAnnotations;

namespace Godzilla.Application.DTOs.Locacao
{
    public class LocacaoPutDto
    {
        [Required(ErrorMessage = "Id da locacao é obrigatório.")]
        public Guid LocacaoId {get; set;}
        
        public DateTime? DataDevolucao {get; set;}
    }
}