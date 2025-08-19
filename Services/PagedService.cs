using Microsoft.EntityFrameworkCore;
using ProvaPub.Repository;

public class PagedService<T> where T : class
{
    protected readonly TestDbContext _ctx;
    protected readonly DbSet<T> _dbSet;

    public PagedService(TestDbContext ctx)
    {
        _ctx = ctx;
        _dbSet = ctx.Set<T>();
    }

    public PagedResult<T> List(int page, int pageSize = 10)
    {
        var query = _dbSet.OrderBy(e => EF.Property<int>(e, "Id"));
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        int totalCount = _dbSet.Count();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            HasNext = totalCount > page * pageSize
        };
    }
}
