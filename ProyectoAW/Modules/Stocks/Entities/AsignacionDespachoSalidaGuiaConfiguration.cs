using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public sealed class AsignacionDespachoSalidaGuiaConfiguration : IEntityTypeConfiguration<AsignacionDespachoSalidaGuia>
{
    public void Configure(EntityTypeBuilder<AsignacionDespachoSalidaGuia> builder)
    {
        builder.ToTable("AsignacionDespachoSalidaGuia", table => table.HasCheckConstraint(
            "CK_AsignacionDespachoSalidaGuia_Cantidad", "Cantidad > 0"));
        builder.HasKey(item => item.IdAsignacionDespachoSalidaGuia);
        builder.HasIndex(item => new { item.IdLecturaGuia, item.IdUbicacionDespacho }).IsUnique();
        builder.HasOne(item => item.Lectura).WithMany().HasForeignKey(item => item.IdLecturaGuia)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.UbicacionDespacho).WithMany().HasForeignKey(item => item.IdUbicacionDespacho)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
