using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core;
using Core.Shared;

namespace InfoStructure.ModelConfig
{
    internal sealed class DepartamentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("departments");
            
            builder.HasKey(x => x.Id).HasName("pk_departments");

            builder.Property(d => d.Id)
                .HasColumnName("id")
                .HasConversion(
                    id => id.Value,
                    value => new DepartmentId(value))
                .ValueGeneratedNever()
                .IsRequired();

            builder.Property(d => d.Name)
                .HasColumnName("name")
                .HasConversion(
                    nameof => nameof.Value,
                    value => DOnotEmptyString.Create(value, 100))
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(d => d.Identifier)
                .HasColumnName("identifier")
                .HasConversion(
                    identifier => identifier.Value,
                    value => DOnotEmptyString.Create(value, 100))
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(d => d.ParentId)
                .HasColumnName("parent_id")
                .HasConversion(
                    id => id!.Value.Value,
                    value => new DepartmentId(value))
                .IsRequired(false);

            builder.HasOne<Department>()
                .WithMany()
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientNoAction);

            builder.Property(d => d.Path)
                .HasColumnName("path")
                .HasConversion(
                    path => path.Path,
                    value => TreePath.Create(value))
                .IsRequired();

            builder.ComplexProperty(d => d.LifeTime, lifeTime =>
            {
                lifeTime.Property(t => t.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                lifeTime.Property(t => t.UpdatedAt)
                    .HasColumnName("updated_at")
                    .IsRequired();

                lifeTime.Property(t => t.DeletedAt)
                    .HasColumnName("deleted_at")
                    .IsRequired(false);

                lifeTime.Ignore(t => t.IsDeleted);
            });
        }
    }
}
