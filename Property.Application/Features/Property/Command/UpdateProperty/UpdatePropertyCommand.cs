using MediatR;
using Property.Application.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Property.Application.Features.Property.Command.UpdateProperty
{
    public class UpdatePropertyCommand : IRequest<BaseCommandResponse>
    {
        public Guid Id { get; set; }
        public UpdatePropertyDto? UpdatePropertyDto { get; set; }   
    
    }
}
