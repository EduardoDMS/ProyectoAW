using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities;

public class RecepcionProductoGuiaConfiguration : IEntityTypeConfiguration<RecepcionProductoGuia>
{
    public void Configure(EntityTypeBuilder<RecepcionProductoGuia> builder)
    {
        builder.ToTable("RecepcionProductoGuia", table => table.HasCheckConstraint(
            "CK_RecepcionProductoGuia_Cantidad", "CantidadRecibida >= 0"));

        builder.HasKey(recepcion => recepcion.IdRecepcionProductoGuia);
        builder.HasIndex(recepcion => new { recepcion.IdGuia, recepcion.IdProducto }).IsUnique();
        builder.HasIndex(recepcion => new { recepcion.IdGuia, recepcion.FechaRegistroUtc });

        builder.Property(recepcion => recepcion.CodigoLeido).HasMaxLength(100).IsRequired();
        builder.Property(recepcion => recepcion.MotivoProductoExtra).HasMaxLength(300);
        builder.Property(recepcion => recepcion.Lote).HasMaxLength(100);
        builder.Property(recepcion => recepcion.Serie).HasMaxLength(100);
        builder.Property(recepcion => recepcion.Observacion).HasMaxLength(300);
        builder.Property(recepcion => recepcion.FechaRegistroUtc).HasMaxLength(16).IsRequired();

        builder.HasOne(recepcion => recepcion.Guia).WithMany()
            .HasForeignKey(recepcion => recepcion.IdGuia).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(recepcion => recepcion.Producto).WithMany()
            .HasForeignKey(recepcion => recepcion.IdProducto).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(recepcion => recepcion.UsuarioOperador).WithMany()
            .HasForeignKey(recepcion => recepcion.IdUsuarioOperador).OnDelete(DeleteBehavior.Restrict);
    }
}
