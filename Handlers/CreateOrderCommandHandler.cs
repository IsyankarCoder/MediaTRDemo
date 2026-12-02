using MediatR;
using MediaTRDemo.Commands;
using MediaTRDemo.Event;
using MediaTRDemo.Infrastructure;
using MediaTRDemo.Infrastructure.Repositories;
using MediaTRDemo.Infrastructure.UnitofWork;
using MediaTRDemo.Entity;

using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Handlers
{
    public class CreateOrderCommandHandler
        : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductRepository _productRepository;
        private readonly IRepository<Order> _repository;
        public CreateOrderCommandHandler(IMediator mediator,
                                         IRepository<Order> repository,
                                         IProductRepository productRepository, 
                                         IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _productRepository = productRepository;
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {



            var product = new Product()
            {
                Name = "Laptop",
                Price = 50
            };

            var order = new Order()
            {
                Product = product,
                Quantity = request.Quantity
            };

            _repository.Add(order);
          //  _productRepository.Add(product);
            
            var id = await _unitOfWork.SaveChangesAsync(cancellationToken);

            Console.WriteLine($"Order created : {order.OrderId} for Product: {product.Id} ,Quantity : {request.Quantity}");

            await _mediator.Publish(new OrderPlacedEvent(order.OrderId.ToString(), request.ProductId, request.Quantity), cancellationToken);

            return order.ProductId;
        }
    }

}
