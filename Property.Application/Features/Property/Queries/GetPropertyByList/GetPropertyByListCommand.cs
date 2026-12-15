
using MediatR;

namespace Property.Application.Features.Property.Queries.GetPropertyByList;

public class GetPropertyByListCommand : IRequest<List<GetPropertyByListDto>>
{
}
