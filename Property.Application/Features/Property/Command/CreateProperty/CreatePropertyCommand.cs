

using MediatR;
using Property.Application.Responses;

namespace Property.Application.Features.Property.Command.CreateProperty;

public class CreatePropertyCommand : IRequest<BaseCommandResponse>
{
   public CreatePropertyDto? CreatePropertyDto { get; set; }
}
