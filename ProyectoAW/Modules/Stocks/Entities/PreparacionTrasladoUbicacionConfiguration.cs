using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public class PreparacionTrasladoUbicacionConfiguration : IEntityTypeConfiguration<PreparacionTrasladoUbicacion>
{
    public void Configure(EntityTypeBuilder<PreparacionTrasladoUbicacion> builder)
    {
        builder.ToTable("PreparacionesTrasladoUbicacion", table =>
            table.HasCheckConstraint("CK_PreparacionTraslado_Estado", "[Estado] IN (1, 2, 3)"));
        builder.HasKey(x => x.IdPreparacionTraslado);
        builder.Property(x => x.IdPreparacionTraslado).UseIdentityColumn();
        builder.Property(x => x.NumeroMovimiento).HasMaxLength(24).HasComputedColumnSql(
            "('MOV-'+CASE WHEN [IdPreparacionTraslado] < 100000 THEN RIGHT('00000'+CONVERT(varchar(20),[IdPreparacionTraslado]),5) ELSE CONVERT(varchar(20),[IdPreparacionTraslado]) END)", stored: true);
        builder.HasIndex(x => x.NumeroMovimiento).IsUnique().HasFilter(null);
        builder.Property(x => x.Estado).HasDefaultValue(EstadoTrasladoUbicacion.EnProceso);
        builder.Property(x => x.FechaRegistro).HasMaxLength(16).IsRequired();
        builder.HasOne(x => x.Almacen).WithMany().HasForeignKey(x => x.IdAlmacen).OnDelete(DeleteBehavior.Restrict);
    }
}
