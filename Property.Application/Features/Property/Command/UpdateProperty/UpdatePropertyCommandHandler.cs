using MediatR;
using Property.Application.Contract.Persistence;
using Property.Application.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Property.Application.Features.Property.Command.UpdateProperty;

public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, BaseCommandResponse>
{
    private readonly IPropertyRepository _propertyRepository;

    public UpdatePropertyCommandHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<BaseCommandResponse> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var property = await _propertyRepository.GetPropertyByIdAsync(request.Id);
        if (property is null)
        {
            response.Success = false;
            response.Message = "Property not found.";
            return response;
        }
        var dto = request.UpdatePropertyDto;
        if (dto is null)
        {
            response.Success = false;
            response.Message = "Cannot find any property data.";
            return response;
        }
        property.Area = dto.Area;
        property.City = dto.City;
        property.Price = dto.Price;
        property.Room = dto.Room;
        property.ImageUrl = dto.ImageUrl;
        await _propertyRepository.UpdatePropertyAsync(request.Id, property);
        response.Success = true;
        response.Message = "Property updated successfully.";
        return response;
    }
}
