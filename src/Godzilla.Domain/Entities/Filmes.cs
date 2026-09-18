using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Exceptions;

namespace Godzilla.Domain.Entities
{
    public class Filmes
    {
        public Guid FilmeId {get; set;} = Guid.NewGuid();
        public string? Titulo {get; set;} 
        public string? Diretor {get; set;}
        public int Estoque {get; set;}
        public bool Excluido {get; set;} = false;

        [JsonIgnore]
        public ICollection<Locacao> Locacoes {get; set;}

        public Filmes()
        {
            this.Locacoes = new Collection<Locacao>();
        }

        public void BaixaEstoque()
        {
            if(this.Estoque <= 0)
                throw new RegraNegocioException("Filme indisponível em estoque.", 403);

            this.Estoque--;
        }

        public void DevolucaoEstoque(){
            this.Estoque++;
        }
    }
}