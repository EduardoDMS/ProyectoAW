using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Stocks.Entities
{
    public class StockAlmacenConfiguration : IEntityTypeConfiguration<StockAlmacen>
    {
        public void Configure(EntityTypeBuilder<StockAlmacen> builder)
        {
            builder.HasKey(s => s.IdStockAlmacen);

            builder.Property(s => s.IdStockAlmacen)
                   .ValueGeneratedOnAdd();
            builder.HasIndex(s => new { s.IdAlmacen, s.IdProducto }).IsUnique();

            builder.ToTable("StockAlmacen", table =>
            {
                table.HasCheckConstraint("CK_StockAlmacen_StockActual_NoNegativo", "StockActual >= 0");
                table.HasCheckConstraint("CK_StockAlmacen_StockComprometido_NoNegativo", "StockComprometido >= 0");
                table.HasCheckConstraint("CK_StockAlmacen_StockDisponible_NoNegativo", "StockDisponible >= 0");
                table.HasCheckConstraint(
                    "CK_StockAlmacen_StockDisponible_Calculado",
                    "StockDisponible = StockActual - StockComprometido");
            });

            builder.Property(s => s.StockActual);
            builder.Property(s => s.StockComprometido).HasDefaultValue(0);
            builder.Property(s => s.StockDisponible).HasDefaultValue(0);

            builder.Property(s => s.FechaUltimoRegitro)
                   .HasMaxLength(16)
                   .HasDefaultValueSql("LEFT(CONVERT(varchar(19), GETDATE(), 120), 16)")
                   .ValueGeneratedOnAdd();

            builder.HasOne(s => s.Almacen)
                   .WithMany(a => a.StockAlmacen)
                   .HasForeignKey(s => s.IdAlmacen)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Producto)
                   .WithMany(p => p.StockAlmacen)
                   .HasForeignKey(s => s.IdProducto)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
