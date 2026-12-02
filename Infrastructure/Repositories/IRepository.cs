using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Infrastructure.Repositories
{
    public interface IRepository<TEntity>
        where TEntity : class
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);

        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        //Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
