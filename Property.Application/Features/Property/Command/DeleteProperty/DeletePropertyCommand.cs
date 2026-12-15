
using MediatR;
using Property.Application.Responses;

namespace Property.Application.Features.Property.Command.DeleteProperty;

public class DeletePropertyCommand : IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
