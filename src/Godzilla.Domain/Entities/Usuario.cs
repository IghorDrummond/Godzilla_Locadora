using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Godzilla.Domain.Entities;
using Godzilla.Domain.Enums;

namespace Godzilla.Domain.Entities
{
    public class Usuario
    {
        public Guid UsuarioId {get; set;} = Guid.NewGuid();
        public string? Nome {get; set;}
        public string? Email {get; set;}
        public byte[] PasswordHash {get; set;} = Array.Empty<byte>();
        public byte[] PasswordSalt {get; set;} = Array.Empty<byte>();
        public bool Excluido {get; set;} = false;

        public PermissaoUsuario Perfil {get; set;} = PermissaoUsuario.Comum;

        [JsonIgnore]
        public ICollection<Locacao> Locacoes {get; set;}

        public Usuario()
        {
            this.Locacoes = new Collection<Locacao>();
        }

    }
}