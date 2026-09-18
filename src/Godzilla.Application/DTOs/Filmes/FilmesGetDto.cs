namespace Godzilla.Application.DTOs.Filmes
{
    public class FilmesGetDto
    {
        public Guid FilmeId {get; set;} = Guid.NewGuid();
        public string? Titulo {get; set;} 
        public string? Diretor {get; set;}
        public int Estoque {get; set;}
    }
}