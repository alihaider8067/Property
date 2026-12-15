using MediatR;
using Property.Application.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Property.Application.Features.Property.Queries.GetPropertyById;

public class GetPropertyByIdCommand : IRequest<GetPropertyByIdDto>
{
    public Guid Id { get; set; }
    
}
