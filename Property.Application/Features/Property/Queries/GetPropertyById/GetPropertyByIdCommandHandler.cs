using MediatR;
using Property.Application.Contract.Persistence;
using Property.Domain;
namespace Property.Application.Features.Property.Queries.GetPropertyById;

public class GetPropertyByIdCommandHandler : IRequestHandler<GetPropertyByIdCommand, GetPropertyByIdDto>
{
    private  readonly IPropertyRepository _propertyRepository;

    public GetPropertyByIdCommandHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }
    public async Task<GetPropertyByIdDto> Handle(GetPropertyByIdCommand request, CancellationToken cancellationToken)
    {
        var property = await _propertyRepository.GetPropertyByIdAsync(request.Id);
        if (property == null)
        {
            return null;
        }
        return  new GetPropertyByIdDto
        {
            Area = property.Area,
            City = property.City,
            Price = property.Price,
            Room = property.Room,
            Slug = property.Slug,
            ImageUrl = property.ImageUrl
        };
       
    }
}
