using Microsoft.EntityFrameworkCore;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Entities;
using Godzilla.Infrastructure.Data;
using Godzilla.Domain.Exceptions;

namespace Godzilla.Infrastructure.Repositories
{
    public class FilmesRepository : IFilmesRepository
    {
        private readonly GodzillaDbContext _context;

        private readonly ILocacaoRepository _locacaoRepository;

        public FilmesRepository(GodzillaDbContext context, ILocacaoRepository locacaoRepository)
        {
            this._context = context;
            this._locacaoRepository = locacaoRepository;
        }

        public async Task<Filmes?> GetByIdAsync(Guid id)
        {
            return await this._context.Filmes
                .FirstOrDefaultAsync(f => f.FilmeId == id && !f.Excluido);
        }

        public async Task<IEnumerable<Filmes>?> GetSearchAsync(string title, int pagina = 1)
        {
            const int tamanhoPagina = 10;

            return await this._context.Filmes 
                .AsNoTracking()
                .Where(c => !c.Excluido && EF.Functions.Like(c.Titulo.ToUpper().Trim(), $"%{title.ToUpper().Trim()}%") && !c.Excluido)
                .Skip((pagina -1) * tamanhoPagina) 
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<IEnumerable<Filmes>> GetAllAsync(int pagina = 1)
        {
            const int tamanhoPagina = 10;

            return await this._context.Filmes
                .AsNoTracking()
                .Where(f => !f.Excluido)
                .OrderBy(f => f.Titulo)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<Filmes> AddAsync(Filmes filmes)
        {
            await this._context.Filmes.AddAsync(filmes);
            await this._context.SaveChangesAsync();

            return filmes;
        }

        public async Task<Filmes> UpdateAsync(Filmes filmes)
        {
            this._context.Filmes.Update(filmes);
            await this._context.SaveChangesAsync();

            return filmes;
        }

        public async Task<Filmes?> DeleteAsync(Guid id)
        {
            if((await this._locacaoRepository.ContemFilmeAlocadoAsync(id)))
                throw new RegraNegocioException("Filme contém alocações ativas.", 403);

            var filme = await this._context.Filmes.FindAsync(id);

            if (filme is null)
                return null;

            filme.Excluido = true;
            await this._context.SaveChangesAsync();

            return filme;
        }
    }
}
