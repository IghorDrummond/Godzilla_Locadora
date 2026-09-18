using System.ComponentModel.DataAnnotations;

namespace Godzilla.Application.DTOs.Filmes
{
    public class FilmesPutDto
    {
        [Required(ErrorMessage = "Id do Filme é obrigatório.")]
        public Guid FilmeId {get; set;}
        
        [Required(ErrorMessage = "Titulo do Filme é obrigatório.")]
        [StringLength(150, ErrorMessage = "Tamanho do Titulo maior que o permitido de caracteres (150).")]
        public string? Titulo {get; set;} 

        [Required(ErrorMessage = "Diretor do Filme é obrigatório.")]
        [StringLength(150, ErrorMessage = "Tamanho nome do Diretor maior que o permitido de caracteres (150).")]
        public string? Diretor {get; set;}

        [Required(ErrorMessage = "Estoque é obrigatório ser informado.")]
        [Range(1, int.MaxValue, ErrorMessage = "Estoque tem que ser no minímo 1.")]
        public int Estoque {get; set;}
    }
}