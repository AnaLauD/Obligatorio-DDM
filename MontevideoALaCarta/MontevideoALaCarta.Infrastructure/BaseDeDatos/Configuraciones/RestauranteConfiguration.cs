using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class RestauranteConfiguration : IEntityTypeConfiguration<Restaurante>
    {
        public void Configure(EntityTypeBuilder<Restaurante> builder)
        {
            builder.ToTable("Restaurantes");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Nombre).IsRequired().HasMaxLength(120);
            builder.Property(r => r.TipoCocina).IsRequired().HasMaxLength(80);
            builder.Property(r => r.Barrio).IsRequired().HasMaxLength(80);
            builder.Property(r => r.Direccion).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Activo).IsRequired();
            builder.HasIndex(r => new { r.Nombre, r.Barrio }).IsUnique();
        }
    }
}
