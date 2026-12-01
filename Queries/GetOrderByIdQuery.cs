using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using MediaTRDemo.Entity;

namespace MediaTRDemo.Queries
{
    public record GetOrderByIdQuery(string OrderId) 
        : IRequest<Order>;
    
    
}
