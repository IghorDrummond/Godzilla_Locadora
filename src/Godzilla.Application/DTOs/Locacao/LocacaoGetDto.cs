namespace Godzilla.Application.DTOs.Locacao
{
    public class LocacaoGetDto
    {
        public Guid LocacaoId {get; set;} 
        public Guid UsuarioId {get; set;}
        public Guid FilmeId   {get; set;}
        public DateTime DataAluguel {get; set;} 
        public DateTime? DataDevolucao {get; set;}
    }
}