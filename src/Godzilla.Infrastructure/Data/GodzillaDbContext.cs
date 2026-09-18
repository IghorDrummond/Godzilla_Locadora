using Microsoft.EntityFrameworkCore;
using Godzilla.Domain.Entities;

namespace Godzilla.Infrastructure.Data
{
    public class GodzillaDbContext : DbContext
    {
        public DbSet<Filmes> Filmes {get; set;}
        public DbSet<Locacao> Locacoes {get; set;}
        public DbSet<Usuario> Usuarios {get; set;}

        public GodzillaDbContext(DbContextOptions<GodzillaDbContext> context) : base(context){}

        protected override void OnModelCreating(ModelBuilder modelBuild)
        {
            base.OnModelCreating(modelBuild);

            modelBuild.ApplyConfigurationsFromAssembly(typeof(GodzillaDbContext).Assembly);
        }
    }
}