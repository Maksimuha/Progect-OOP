using Core;
using Core.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infostructure.ModelConfig
{
    internal sealed class LocationConfig : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.ToTable("locations");

            builder.HasKey(x => x.Id).HasName("pk_locations");

            builder.Property(x => x.Id)
                .HasColumnName("id")
                .HasConversion(
                    id => id.Value,
                    value => new LocationId(value))
                .ValueGeneratedNever();    
            
            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasConversion(
                    name => name.Value,
                    value => DOnotEmptyString.Create(value, 100))
                .HasMaxLength(100)
                .IsRequired();
            
            builder.Property(x => x.Address)
                .HasColumnName("address")
                .HasConversion(
                    address => address.Value,
                    value => DOnotEmptyString.Create(value, 200))
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.TimeZone)
                .HasColumnName("time_zone")
                .HasConversion(
                    zone => zone.Value.Value,
                    value => TimeZonee.Create(DOnotEmptyString.Create(value, 100)))
                .HasMaxLength(100)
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
}
