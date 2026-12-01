using MediatR;
using MediaTRDemo.Entity;
using MediaTRDemo.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Handlers
{
    public class GetOrderByIdQueryHandler
        : IRequestHandler<GetOrderByIdQuery, Order>
    {
        public async Task<Order> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = new Order(

                request.OrderId,
                "Laptop123",
                2);

            return order;
        }
    }
}
