

using MediatR;
using Property.Application.Contract.Persistence;

namespace Property.Application.Features.Property.Queries.GetPropertyByList;

public class GetPropertyByListCommandHandler : IRequestHandler<GetPropertyByListCommand, List<GetPropertyByListDto>>
{
    private readonly IPropertyRepository _propertyRepository;

    public GetPropertyByListCommandHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }
    public async Task<List<GetPropertyByListDto>> Handle(GetPropertyByListCommand request, CancellationToken cancellationToken)
    {
       var properties = await _propertyRepository.GetAllPropertiesAsync();
        var propertyDtos = properties.Select(p => new GetPropertyByListDto
        {
            Id = p.Id,
            Area = p.Area,
            City = p.City,
            Price = p.Price,
            Room = p.Room,
            Slug = p.Slug,
            ImageUrl = p.ImageUrl
        }).ToList();
        return propertyDtos;
    }
}
