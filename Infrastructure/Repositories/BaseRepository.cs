using MediaTRDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Infrastructure.Repositories
{
    public abstract class BaseRepository<TEntity>
         : IRepository<TEntity>
         where TEntity : class
    {
        private readonly ApplicationDbContext _applicationDbContext;
        protected readonly DbSet<TEntity> Entity;
        public BaseRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            Entity = _applicationDbContext.Set<TEntity>();
        }
        public virtual void  Add(TEntity entity)
        {
            Entity.Add(entity);
        }

        public virtual void Delete(TEntity entity)
        {
            Entity.Remove(entity);
        }
        public virtual void Update(TEntity entity)
        {
            Entity.Update(entity);
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await Entity.ToListAsync(cancellationToken);
        }
         
       

        
    }
}
