using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public class DetalleTrasladoUbicacionConfiguration : IEntityTypeConfiguration<DetalleTrasladoUbicacion>
{
    public void Configure(EntityTypeBuilder<DetalleTrasladoUbicacion> b)
    {
        b.ToTable("DetallesTrasladoUbicacion", t => t.HasCheckConstraint("CK_DetalleTraslado_Cantidad", "[Cantidad] > 0"));
        b.HasKey(x => x.IdDetalleTraslado);
        b.HasIndex(x => new { x.IdPreparacionTraslado, x.IdProducto, x.IdUbicacionOrigen }).IsUnique();
        b.HasOne(x => x.Preparacion).WithMany(x => x.Detalles).HasForeignKey(x => x.IdPreparacionTraslado).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.UbicacionOrigen).WithMany().HasForeignKey(x => x.IdUbicacionOrigen).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DestinoTrasladoUbicacionConfiguration : IEntityTypeConfiguration<DestinoTrasladoUbicacion>
{
    public void Configure(EntityTypeBuilder<DestinoTrasladoUbicacion> b)
    {
        b.ToTable("DestinosTrasladoUbicacion", t => t.HasCheckConstraint("CK_DestinoTraslado_Cantidad", "[Cantidad] > 0"));
        b.HasKey(x => x.IdDestinoTraslado);
        b.HasIndex(x => new { x.IdDetalleTraslado, x.IdUbicacionDestino }).IsUnique();
        b.HasOne(x => x.Detalle).WithMany(x => x.Destinos).HasForeignKey(x => x.IdDetalleTraslado).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.UbicacionDestino).WithMany().HasForeignKey(x => x.IdUbicacionDestino).OnDelete(DeleteBehavior.Restrict);
    }
}
