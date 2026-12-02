using MediaTRDemo.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Infrastructure.Repositories
{
    public interface IProductRepository:IRepository<Product>
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAny(Guid id, CancellationToken cancellationToken = default);
    }
}
