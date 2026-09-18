using Godzilla.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Godzilla.Infrastructure.EntitiesConfiguration
{
    public class LocacaoConfiguration : IEntityTypeConfiguration<Locacao>
    {
        public void Configure(EntityTypeBuilder<Locacao> builder)
        {
            builder.HasKey(c => c.LocacaoId);

            builder.Property(c => c.UsuarioId)
                .IsRequired();

            builder.Property(c => c.FilmeId)
                .IsRequired();

            builder.HasIndex(c => c.UsuarioId)
                .IsUnique()
                .HasFilter("\"DataDevolucao\" IS NULL AND \"Excluido\" = 0");

            builder.HasOne(c => c.Usuarios)
                .WithMany(u => u.Locacoes)  
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Filmes)
                .WithMany(u => u.Locacoes)  
                .HasForeignKey(c => c.FilmeId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}