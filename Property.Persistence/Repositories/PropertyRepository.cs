
using Microsoft.EntityFrameworkCore;
using PropertyEntity = Property.Domain.Property;
using Property.Application.Contract.Persistence;
namespace Property.Persistence.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly PropertyDbContext _dbContext;

    public PropertyRepository(PropertyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<PropertyEntity>> GetAllPropertiesAsync()
    {
        return await _dbContext.Properties.ToListAsync();
    }

    public async Task<PropertyEntity?> GetPropertyByIdAsync(Guid id)
    {
        return await _dbContext.Properties.FindAsync(id);
    }

    public async Task<PropertyEntity> CreatePropertyAsync(PropertyEntity property)
    {
        _dbContext.Properties.Add(property);
        await _dbContext.SaveChangesAsync();

        return property;
    }

    public async Task<PropertyEntity> UpdatePropertyAsync(
        Guid id, PropertyEntity property)
    {
        var existingProperty = await _dbContext.Properties.FindAsync(id);

        if (existingProperty == null)
            throw new Exception("Property not found");

        existingProperty.Area = property.Area;
        existingProperty.City = property.City;
        existingProperty.Price = property.Price;
        existingProperty.Room = property.Room;
        existingProperty.Slug = property.Slug;
        existingProperty.ImageUrl = property.ImageUrl;

        await _dbContext.SaveChangesAsync();

        return existingProperty;
    }

    public async Task DeletePropertyAsync(PropertyEntity property)
    {
        _dbContext.Properties.Remove(property);
        await _dbContext.SaveChangesAsync();
    }
}


       
