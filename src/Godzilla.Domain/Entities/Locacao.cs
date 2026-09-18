using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;

namespace Godzilla.Domain.Entities
{
    public class Locacao
    {
        public Guid LocacaoId {get; set;}         = Guid.NewGuid();
        public Guid UsuarioId {get; set;}
        public Guid FilmeId   {get; set;}
        public DateTime DataAluguel {get; set;}   = DateTime.UtcNow;
        public DateTime? DataDevolucao {get; set;}
        public bool Excluido {get; set;} = false;

        [JsonIgnore]
        public Filmes? Filmes {get; set;}

        [JsonIgnore]
        public Usuario? Usuarios {get; set;}
    }
}