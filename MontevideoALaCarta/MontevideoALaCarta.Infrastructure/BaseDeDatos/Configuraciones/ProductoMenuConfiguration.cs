using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class ProductoMenuConfiguration : IEntityTypeConfiguration<ProductoMenu>
    {
        public void Configure(EntityTypeBuilder<ProductoMenu> builder)
        {
            builder.ToTable("ProductosMenu");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nombre).IsRequired().HasMaxLength(120);
            builder.Property(p => p.Categoria).IsRequired().HasMaxLength(60);
            builder.Property(p => p.Descripcion).HasMaxLength(500);
            builder.Property(p => p.Precio).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(p => p.Disponible).IsRequired();
            builder.HasOne(p => p.Restaurante).WithMany().HasForeignKey(p => p.RestauranteId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(p => new { p.RestauranteId, p.Categoria, p.Nombre }).IsUnique();
        }
    }
}
