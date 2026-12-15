using Property.Domain;
using Microsoft.EntityFrameworkCore;

namespace Property.Persistence;

public class PropertyDbContext : DbContext
{
    public PropertyDbContext(DbContextOptions<PropertyDbContext> options) : base(options) { }

    public DbSet<Property.Domain.Property> Properties => Set<Property.Domain.Property>();

    protected override void OnModelCreating(ModelBuilder builder)
        => builder.ApplyConfigurationsFromAssembly(typeof(PropertyDbContext).Assembly);
}