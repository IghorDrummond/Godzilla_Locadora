using Microsoft.EntityFrameworkCore;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Entities;
using Godzilla.Infrastructure.Data;

namespace Godzilla.Infrastructure.Repositories
{
    public class LocacaoRepository : ILocacaoRepository
    {
        private readonly GodzillaDbContext _context;

        public LocacaoRepository(GodzillaDbContext context) => this._context = context;

        public async Task<Locacao?> GetByIdAsync(Guid id)
        {
            return await this._context.Locacoes
                    .FirstOrDefaultAsync(Index => 
                        Index.LocacaoId == id 
                        && Index.Excluido != true
                    );
        }

        public async Task<IEnumerable<Locacao>> GetAllAsync(int pagina = 1)
        {
            const int tamanhoPagina = 10;

            return await this._context.Locacoes
                .AsNoTracking()
                .Where(Conditional => Conditional.Excluido != true)
                .OrderByDescending(l => l.DataAluguel)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<Locacao> AddAsync(Locacao locacao)
        {
            await this._context.Locacoes.AddAsync(locacao);
            await this._context.SaveChangesAsync();

            return locacao;
        }

        public async Task<Locacao> UpdateAsync(Locacao locacao)
        {
            this._context.Locacoes.Update(locacao);
            await this._context.SaveChangesAsync();

            return locacao;
        }

        public async Task<bool> PossuiLocacaoAtivaAsync(Guid usuarioId)
        {
            return await this._context.Locacoes
                .AsNoTracking()
                .AnyAsync(l => l.UsuarioId == usuarioId
                            && l.DataDevolucao == null
                            && !l.Excluido);
        }

        public async Task<Locacao?> DeleteAsync(Guid id)
        {
            var locacao = await this._context.Locacoes.FindAsync(id);

            if (locacao is null)
                return null;

            locacao.Excluido = true;
            await this._context.SaveChangesAsync();

            return locacao;
        }

        public async Task<bool> ContemFilmeAlocadoAsync(Guid filmeId)
        {
            return await this._context.Locacoes
                .AsNoTracking()
                .Where(c => c.FilmeId == filmeId
                    && !c.Excluido
                    && c.DataDevolucao == null
                )
                .AnyAsync();
        }
    }
}
