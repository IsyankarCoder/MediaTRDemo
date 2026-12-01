using MediatR;
using MediaTRDemo.Commands;
using MediaTRDemo.Event;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Handlers
{
    public class CreateOrderCommandHandler 
        : IRequestHandler<CreateOrderCommand, string>
    {
        private readonly IMediator _mediator;
        public CreateOrderCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var orderId = Guid.NewGuid().ToString();
            Console.WriteLine($"Order created : {orderId} for Product: {request.ProductId} ,Quantity : {request.Quantity}");

            await _mediator.Publish(new OrderPlacedEvent(orderId, request.ProductId, request.Quantity), cancellationToken);

            return orderId;
        }
    }

}
