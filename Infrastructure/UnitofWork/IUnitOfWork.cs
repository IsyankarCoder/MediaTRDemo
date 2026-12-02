using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Infrastructure.UnitofWork
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
