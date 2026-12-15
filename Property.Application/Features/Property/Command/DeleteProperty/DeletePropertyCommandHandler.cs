
using MediatR;
using Property.Application.Contract.Persistence;
using Property.Application.Responses;

namespace Property.Application.Features.Property.Command.DeleteProperty;

public class DeletePropertyCommandHandler : IRequestHandler<DeletePropertyCommand, BaseCommandResponse>
{
    private readonly IPropertyRepository _propertyRepository;

    public DeletePropertyCommandHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<BaseCommandResponse> Handle(DeletePropertyCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();

        var property = await _propertyRepository.GetPropertyByIdAsync(request.Id);

        if (property is null)
        {
            response.Success = false;
            response.Message = "Property not found.";
            return response;
        }

        await _propertyRepository.DeletePropertyAsync(property);

        response.Success = true;
        response.Message = "Property deleted successfully.";

        return response;
    }
}
