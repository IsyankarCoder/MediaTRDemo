using MediaTRDemo.Entity;
using MediaTRDemo.Infrastructure.Data;

namespace MediaTRDemo.Infrastructure.Repositories
{
    public sealed class OrderRepository(ApplicationDbContext applicationDbContext)
        : BaseRepository<Order>(applicationDbContext)
    {
    }
}
