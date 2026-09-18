using Godzilla.Domain.Entities;

namespace Godzilla.Domain.Interfaces
{
    public interface IFilmesRepository
    {
        Task<Filmes?> GetByIdAsync(Guid id);
        Task<IEnumerable<Filmes>?> GetSearchAsync(string title, int pagina = 1);
        Task<IEnumerable<Filmes>> GetAllAsync(int pagina = 1);
        Task<Filmes> AddAsync(Filmes filmes);
        Task<Filmes> UpdateAsync(Filmes filmes);
        Task<Filmes?> DeleteAsync(Guid id);
    }
}
