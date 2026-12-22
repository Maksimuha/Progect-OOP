using Core;
using Core.Entities;
using Core.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfoStructure.ModelConfig;

internal sealed class DepartmentLocationConfig : IEntityTypeConfiguration<DepartmentLocation>
{
    public void Configure(EntityTypeBuilder<DepartmentLocation> builder)
    {
        builder.ToTable("department_locations");

        builder.HasKey(x => new { x.DepartmentId, x.LocationId })
            .HasName("pk_department_locations");

        builder.HasIndex(x => new { x.DepartmentId, x.LocationName })
            .IsUnique()
            .HasDatabaseName("ux_department_locations_department_address");

        builder.Property(x => x.DepartmentId)
            .HasColumnName("department_id")
            .HasConversion(id => id.Value, value => new DepartmentId(value));

        builder.Property(x => x.LocationId)
            .HasColumnName("location_id")
            .HasConversion(id => id.Value, value => new LocationId(value));

        // AttachLocation сохраняет адрес в свойстве LocationName.
        builder.Property(x => x.LocationName)
            .HasColumnName("location_address")
            .HasConversion(x => x.Value, value => DOnotEmptyString.Create(value, 200))
            .HasMaxLength(200)
            .IsRequired();

        builder.ComplexProperty(x => x.LifeTime, time =>
        {
            time.Property(t => t.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            time.Property(t => t.UpdatedAt)
                .HasColumnName("updated_at")
                .IsRequired();

            time.Property(t => t.DeletedAt)
                .HasColumnName("deleted_at")
                .IsRequired(false);
                
            time.Ignore(t => t.IsDeleted);
        });

        builder.HasOne<Department>()
            .WithMany("_locations")
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Location>()
            .WithMany()
            .HasForeignKey(x => x.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
