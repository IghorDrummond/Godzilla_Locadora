using Microsoft.EntityFrameworkCore;
using Godzilla.Domain.Interfaces;
using Godzilla.Domain.Entities;
using Godzilla.Infrastructure.Data;

namespace Godzilla.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly GodzillaDbContext _context;

        public UsuarioRepository(GodzillaDbContext context) => this._context = context;

        public async Task<IEnumerable<Usuario>> GetAllAsync(int pagina = 1)
        {
            const int tamanhoPagina = 10;

            return await this._context.Usuarios
                .AsNoTracking()
                .Where(Conditional => Conditional.Excluido != true)
                .OrderBy(u => u.Nome)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(Guid id)
        {
            return await this._context.Usuarios
                    .FirstOrDefaultAsync(Index => 
                        Index.UsuarioId == id 
                        && Index.Excluido != true
                    );;
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await this._context.Usuarios
                    .FirstOrDefaultAsync(Index =>
                        Index.Email == email
                        && Index.Excluido != true
                    );
        }

        public async Task<Usuario> AddAsync(Usuario usuario)
        {
            await this._context.Usuarios.AddAsync(usuario);
            await this._context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario> UpdateAsync(Usuario usuario)
        {
            this._context.Usuarios.Update(usuario);
            await this._context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario?> DeleteAsync(Guid id)
        {
            var usuario = await this._context.Usuarios.FindAsync(id);

            if (usuario is null)
                return null;

            usuario.Excluido = true;
            await this._context.SaveChangesAsync();

            return usuario;
        }
    }
}
