using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Commands
{
    public record CreateOrderCommand(string ProductId, int Quantity) 
        : IRequest<string>;
    
    
}
