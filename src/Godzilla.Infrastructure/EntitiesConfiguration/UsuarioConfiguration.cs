using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Godzilla.Domain.Entities;
using Godzilla.Infrastructure.Data.Seeds;

namespace Godzilla.Infrastructure.EntitiesConfiguration
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasKey(c => c.UsuarioId);

            builder.Property(c => c.Nome)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.PasswordHash)
                .IsRequired();

            builder.Property(c => c.PasswordSalt)
                .IsRequired();

            builder.Property(c => c.Perfil)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasData(UsuarioSeed.Data);

            builder.HasIndex(c => c.Email)
                .IsUnique()
                .HasFilter("\"Excluido\" = 0");
        }
    }
}