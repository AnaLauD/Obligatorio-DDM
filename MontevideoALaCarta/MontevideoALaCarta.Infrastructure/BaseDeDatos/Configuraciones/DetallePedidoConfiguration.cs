using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class DetallePedidoConfiguration : IEntityTypeConfiguration<DetallePedido>
    {
        public void Configure(EntityTypeBuilder<DetallePedido> builder)
        {
            builder.ToTable("DetallesPedido");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.NombreProducto).IsRequired().HasMaxLength(120);
            builder.Property(d => d.PrecioUnitario).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(d => d.Cantidad).IsRequired();
            builder.Ignore(d => d.Subtotal);
            builder.HasOne<ProductoMenu>().WithMany().HasForeignKey(d => d.ProductoMenuId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
