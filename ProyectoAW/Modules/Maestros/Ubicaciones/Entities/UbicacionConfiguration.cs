using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProyectoAW.Modules.Maestros.Ubicaciones.Entities
{
    public class UbicacionConfiguration : IEntityTypeConfiguration<Ubicacion>
    {
        public void Configure(EntityTypeBuilder<Ubicacion> builder)
        {
            builder.HasKey(u => u.IdUbicacion);

            builder.Property(u => u.Codigo)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Nombre)
                   .HasColumnName("Descripcion")
                   .HasMaxLength(150);

            builder.Property(u => u.Activo)
                   .IsRequired();

            builder.Property(u => u.EsUbicacionDespacho)
                   .HasDefaultValue(false);


            builder.Property(u => u.FchRegistro)
                   .IsRequired()
                   .HasMaxLength(16)
                   .HasDefaultValueSql("LEFT(CONVERT(varchar(19), GETDATE(), 120), 16)")
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.FchModificacion).HasMaxLength(16);

            builder.HasIndex(u => u.Codigo)
                   .IsUnique();

            builder.Property(u => u.FchModificacion)
                   .IsRequired(false);

            builder.HasOne(u => u.Almacen)
                   .WithMany(a => a.Ubicaciones)
                   .HasForeignKey(u => u.IdAlmacen)
                   .OnDelete(DeleteBehavior.Restrict);






        }
    }
}



