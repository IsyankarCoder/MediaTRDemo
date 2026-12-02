using MediatR;
using MediaTRDemo.Entity;
using MediaTRDemo.Infrastructure.Repositories;
using MediaTRDemo.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Handlers
{
    public class GetProductByIdQueryHandler
        : IRequestHandler<GetProductByIdQuery, Product>
    {
        private readonly IProductRepository _productRepository;
        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
            return product;
        }
    }
}
