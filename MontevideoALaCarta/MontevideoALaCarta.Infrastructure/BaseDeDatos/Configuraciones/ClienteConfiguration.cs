using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Nombre).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(s => s.Email).IsUnique();
            builder.Property(s => s.Bloqueado).IsRequired();

            builder.Property(s => s.TipoCategoria)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            // La instancia de Strategy se reconstruye desde TipoCategoria, no es columna
            builder.Ignore(s => s.Categoria);
        }
    }
}