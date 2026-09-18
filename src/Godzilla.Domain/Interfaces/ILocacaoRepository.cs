using Godzilla.Domain.Entities;

namespace Godzilla.Domain.Interfaces
{
    public interface ILocacaoRepository
    {
        Task<Locacao?> GetByIdAsync(Guid id);
        Task<IEnumerable<Locacao>> GetAllAsync(int pagina = 1);
        Task<Locacao> AddAsync(Locacao locacao);
        Task<Locacao> UpdateAsync(Locacao locacao);
        Task<bool> PossuiLocacaoAtivaAsync(Guid usuarioId);
        Task<Locacao?> DeleteAsync(Guid id);
        Task<bool> ContemFilmeAlocadoAsync(Guid filmeId);
    }
}
