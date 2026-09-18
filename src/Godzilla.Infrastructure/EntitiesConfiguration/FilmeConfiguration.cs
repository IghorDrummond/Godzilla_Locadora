using Godzilla.Domain.Entities;
using Godzilla.Infrastructure.Data.Seeds;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Godzilla.Infrastructure.EntitiesConfiguration
{
    public class FilmeConfiguration : IEntityTypeConfiguration<Filmes>
    {
        public void Configure(EntityTypeBuilder<Filmes> builder)
        {
            builder.HasKey(c => c.FilmeId);

            builder.Property(c => c.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Diretor)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Estoque)
                .IsRequired()
                .IsConcurrencyToken();

            builder.HasData(FilmeSeed.Data);
        }
    }
}