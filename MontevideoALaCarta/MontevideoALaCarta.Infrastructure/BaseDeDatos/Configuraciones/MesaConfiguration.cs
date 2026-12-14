using MontevideoALaCarta.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos.Configuraciones
{
    public class MesaConfiguration : IEntityTypeConfiguration<Mesa>
    {
        public void Configure(EntityTypeBuilder<Mesa> builder)
        {
            builder.ToTable("Mesas");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Capacidad).IsRequired();
            builder.Property(e => e.Inactiva).IsRequired();
            builder.Property(e => e.ConsumoMinimoPorHora).HasColumnType("decimal(18,2)").IsRequired();

            builder.HasOne<Restaurante>()
                   .WithMany()
                   .HasForeignKey(e => e.RestauranteId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Autorrelación recursiva (Composite simplificado)
            builder.HasOne(e => e.MesaPadre)
                   .WithMany(e => e.SubMesas)
                   .HasForeignKey(e => e.MesaPadreId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(e => e.SubMesas)
                   .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}