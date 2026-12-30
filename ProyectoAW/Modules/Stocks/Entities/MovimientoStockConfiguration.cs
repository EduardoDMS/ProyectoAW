using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoAW.Modules.Seguridad.Perfiles.Entites;

namespace ProyectoAW.Modules.Stocks.Entities
{
    public class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
    {
        public void Configure(EntityTypeBuilder<MovimientoStock> builder)
        {
            builder.HasKey(m => m.IdMovimientoStock);
            builder.Property(m => m.IdMovimientoStock).ValueGeneratedOnAdd();
            builder.HasIndex(m => new { m.IdGuia, m.IdProducto }).IsUnique()
                .HasFilter("[IdGuia] IS NOT NULL");
            builder.HasIndex(m => m.IdSolicitudTraslado).IsUnique()
                .HasFilter("[IdSolicitudTraslado] IS NOT NULL");
            builder.Property(m => m.ClaseMovimiento).HasDefaultValue(ClaseMovimientoStock.Guia);
            builder.ToTable("MovimientoStock", table =>
            {
                table.HasCheckConstraint("CK_MovimientoStock_Cantidad", "Cantidad >= 0");
                table.HasCheckConstraint("CK_MovimientoStock_Clase", """
                    ([ClaseMovimiento] = 0 AND [IdGuia] IS NOT NULL AND [IdTipoOperacion] IS NOT NULL AND [IdSolicitudTraslado] IS NULL)
                    OR ([ClaseMovimiento] = 1 AND [IdGuia] IS NULL AND [IdTipoOperacion] IS NULL
                    AND [IdSolicitudTraslado] IS NOT NULL AND [Cantidad] > 0
                    AND [IdUbicacionOrigen] IS NOT NULL AND [IdUbicacionDestino] IS NOT NULL
                    AND [IdUbicacionOrigen] <> [IdUbicacionDestino])
                    """);
            });

            builder.Property(m => m.Cantidad)
                   .IsRequired();

            builder.Property(m => m.FchMovimiento)
                   .HasMaxLength(16)
                   .ValueGeneratedOnAdd();

            builder.Property(m => m.Observacion)
                   .HasMaxLength(300);

            builder.Property(m => m.CantidadDiferenciada);



            builder.HasOne(m => m.Producto)
                   .WithMany(p => p.MovimientoStocks)
                   .HasForeignKey(m => m.IdProducto)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Almacen)
                   .WithMany(a => a.MovimientoStock)
                   .HasForeignKey(m => m.IdAlmacen)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.OperacionGuias)
                   .WithMany(o => o.MovimientoSTock)
                   .HasForeignKey(m => m.IdTipoOperacion)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Guia)
                   .WithMany(g => g.MovimientoStocks)
                   .HasForeignKey(m => m.IdGuia)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Usuario)
                   .WithMany(u => u.MovimientoStock)
                   .HasForeignKey(m => m.IdUsuarioOperador)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.UbicacionOrigen).WithMany()
                   .HasForeignKey(m => m.IdUbicacionOrigen).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(m => m.UbicacionDestino).WithMany()
                   .HasForeignKey(m => m.IdUbicacionDestino).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
