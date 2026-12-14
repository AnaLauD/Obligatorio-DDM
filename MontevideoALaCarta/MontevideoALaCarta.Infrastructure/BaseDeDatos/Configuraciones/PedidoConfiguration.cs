using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("Pedidos");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.CreadoUtc).IsRequired();
            builder.Property(p => p.Estado).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property<byte[]>("RowVersion").IsRowVersion();
            builder.Ignore(p => p.Total);

            builder.HasOne(p => p.Cliente).WithMany().HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Restaurante).WithMany().HasForeignKey(p => p.RestauranteId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Mesa).WithMany().HasForeignKey(p => p.MesaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Detalles).WithOne().HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(p => p.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
