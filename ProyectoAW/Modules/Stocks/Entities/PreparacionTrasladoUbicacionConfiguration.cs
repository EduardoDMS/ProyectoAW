using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public class PreparacionTrasladoUbicacionConfiguration : IEntityTypeConfiguration<PreparacionTrasladoUbicacion>
{
    public void Configure(EntityTypeBuilder<PreparacionTrasladoUbicacion> builder)
    {
        builder.ToTable("PreparacionesTrasladoUbicacion", table =>
            table.HasCheckConstraint("CK_PreparacionTraslado_Cantidad", "Cantidad > 0"));
        builder.HasKey(x => x.IdSolicitud);
        builder.Property(x => x.IdSolicitud).ValueGeneratedNever();
        builder.Property(x => x.FechaRegistro).HasMaxLength(16).IsRequired();
        builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.IdAlmacen).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UbicacionOrigen).WithMany().HasForeignKey(x => x.IdUbicacionOrigen).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UbicacionDestino).WithMany().HasForeignKey(x => x.IdUbicacionDestino).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Movimiento).WithMany().HasForeignKey(x => x.IdMovimientoStock).OnDelete(DeleteBehavior.Restrict);
    }
}
