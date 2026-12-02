using MediaTRDemo.Entity;
using MediaTRDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Infrastructure.Repositories
{
    public sealed class ProductRepository(ApplicationDbContext applicationDbContext) :
        BaseRepository<Product>(applicationDbContext), IProductRepository
    {
        public async Task<bool> ExistsAny(Guid id, CancellationToken cancellationToken = default)
        {
            return await Entity.AnyAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Entity.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }
    }
}
