using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public class UbicacionRecepcionGuiaConfiguration : IEntityTypeConfiguration<UbicacionRecepcionGuia>
{
    public void Configure(EntityTypeBuilder<UbicacionRecepcionGuia> builder)
    {
        builder.ToTable("UbicacionRecepcionGuia", table => table.HasCheckConstraint(
            "CK_UbicacionRecepcionGuia_Cantidad", "Cantidad > 0"));

        builder.HasKey(ubicacion => ubicacion.IdUbicacionRecepcionGuia);
        builder.HasIndex(ubicacion => new { ubicacion.IdRecepcionProductoGuia, ubicacion.IdUbicacionDestino }).IsUnique();

        builder.HasOne(ubicacion => ubicacion.RecepcionProducto)
            .WithMany(recepcion => recepcion.Ubicaciones)
            .HasForeignKey(ubicacion => ubicacion.IdRecepcionProductoGuia)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ubicacion => ubicacion.UbicacionDestino).WithMany()
            .HasForeignKey(ubicacion => ubicacion.IdUbicacionDestino).OnDelete(DeleteBehavior.Restrict);
    }
}
