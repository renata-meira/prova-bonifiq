using ProvaPub.Models;
using ProvaPub.Repository;

public class ProductService
{
    private readonly TestDbContext _ctx;

    public ProductService(TestDbContext ctx)
    {
        _ctx = ctx;
    }

    public PagedResult<Product> ListProducts(int page, int pageSize = 10)
    {
        var query = _ctx.Products
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = query.ToList();
        int totalCount = _ctx.Products.Count();

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            HasNext = totalCount > page * pageSize
        };
    }
}
