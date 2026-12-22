using Core;
using Core.Entities;
using Core.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfoStructure.ModelConfig;

internal sealed class DepartmentPositionConfig : IEntityTypeConfiguration<DepartmentPosition>
{
    public void Configure(EntityTypeBuilder<DepartmentPosition> builder)
    {
        builder.ToTable("department_positions");

        builder.HasKey(x => new { x.DepartmentId, x.PositionId })
            .HasName("pk_department_positions");

        builder.HasIndex(x => new { x.DepartmentId, x.PositionName })
            .IsUnique()
            .HasDatabaseName("ux_department_positions_department_name");

        builder.Property(x => x.DepartmentId)
            .HasColumnName("department_id")
            .HasConversion(id => id.Value, value => new DepartmentId(value));

        builder.Property(x => x.PositionId)
            .HasColumnName("position_id")
            .HasConversion(id => id.Value, value => new PositionId(value));

        builder.Property(x => x.PositionName)
            .HasColumnName("position_name")
            .HasConversion(
                name => name.Value,
                value => DOnotEmptyString.Create(value, Position.POSITION_MAX_NAME_LENGTH))
            .HasMaxLength(Position.POSITION_MAX_NAME_LENGTH)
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
            .WithMany("_positions")
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Position>()
            .WithMany()
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
