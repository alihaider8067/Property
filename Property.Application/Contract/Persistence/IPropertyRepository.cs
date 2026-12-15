namespace Property.Application.Contract.Persistence;

public interface IPropertyRepository
{
    Task<List<Domain.Property>> GetAllPropertiesAsync();

    Task<Domain.Property?> GetPropertyByIdAsync(Guid id);

    Task<Domain.Property> CreatePropertyAsync(Domain.Property property);

    Task<Domain.Property> UpdatePropertyAsync(
        Guid id,
        Domain.Property property);

    Task DeletePropertyAsync(Domain.Property property);
}