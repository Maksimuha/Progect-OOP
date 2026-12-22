using Core;
using Core.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfoStructure.ModelConfig;

internal sealed class PositionConfig : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");
        
        builder.HasKey(x => x.Id).HasName("pk_positions");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasConversion(
                id => id.Value,
                value => new PositionId(value))
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasConversion(
                name => name.Value,
                value => DOnotEmptyString.Create(value, Position.POSITION_MAX_NAME_LENGTH))
            .HasMaxLength(Position.POSITION_MAX_NAME_LENGTH)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasConversion(
                description => description.Value,
                value => DOnotEmptyString.Create(value, Constants.MAX_DESCRIPTION_LENGTH))
            .HasMaxLength(Constants.MAX_DESCRIPTION_LENGTH)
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
    }
}
