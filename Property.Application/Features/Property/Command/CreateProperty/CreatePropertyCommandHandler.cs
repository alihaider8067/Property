
using MediatR;
using Property.Application.Contract.Persistence;
using Property.Application.Responses;
using Property.Domain;
using System.Text.RegularExpressions;

namespace Property.Application.Features.Property.Command.CreateProperty;

public class CreatePropertyCommandHandler
    : IRequestHandler<CreatePropertyCommand, BaseCommandResponse>
{
    private readonly IPropertyRepository _propertyRepository;

    public CreatePropertyCommandHandler(
        IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<BaseCommandResponse> Handle(
        CreatePropertyCommand request,
        CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();

        var dto = request.CreatePropertyDto;

        if (dto is null)
        {
            response.Success = false;
            response.Message = "Cannot find any property data.";
            return response;
        }

        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? Slugify(dto.City ?? string.Empty)
            : dto.Slug.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(slug))
        {
            response.Success = false;
            response.Message = "A valid city or slug is required.";
            return response;
        }

        var property = new Domain.Property
        {
            Id = Guid.NewGuid(),
            Area = dto.Area,
            City = dto.City,
            Price = dto.Price,
            Room = dto.Room,
            Slug = slug,
            ImageUrl = dto.ImageUrl
        };

        await _propertyRepository.CreatePropertyAsync(property);

        response.Success = true;
        response.Id = property.Id;
        response.Message = "Property created successfully.";

        return response;
    }

    private static string Slugify(string text)
    {
        var s = text.Trim().ToLowerInvariant();

        s = Regex.Replace(s, @"[^a-z0-9\s-]", "");
        s = Regex.Replace(s, @"[\s-]+", "-").Trim('-');

        return s;
    }
}
