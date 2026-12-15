
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyEntity = Property.Domain.Property;

namespace Property.Persistence.Configurations.Entities;

public class PropertyConfiguration : IEntityTypeConfiguration<PropertyEntity>
{
    public void Configure(EntityTypeBuilder<PropertyEntity> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Area)
            .HasPrecision(18, 2);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.Room)
            .IsRequired();

        builder.Property(p => p.Slug)
            .HasMaxLength(200);

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(500);
    }
}
