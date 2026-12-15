using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Property.Persistence;

namespace Gympro.Persistence;

public class PropertyDbContextFactory : IDesignTimeDbContextFactory<PropertyDbContext>
{
    public PropertyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PropertyDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Property;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new PropertyDbContext(options);
    }
}