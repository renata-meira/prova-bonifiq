using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;

public class CustomerService
{
    private readonly TestDbContext _ctx;
    private readonly Func<DateTime> _utcNowProvider;

    public CustomerService(TestDbContext ctx, Func<DateTime>? utcNowProvider = null)
    {
        _ctx = ctx;
        _utcNowProvider = utcNowProvider ?? (() => DateTime.UtcNow);
    }

    public PagedResult<Customer> ListCustomers(int page, int pageSize = 10)
    {
        var query = _ctx.Customers
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = query.ToList();
        int totalCount = _ctx.Customers.Count();

        return new PagedResult<Customer>
        {
            Items = items,
            TotalCount = totalCount,
            HasNext = totalCount > page * pageSize
        };
    }

    public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
    {
        if (customerId <= 0) throw new ArgumentOutOfRangeException(nameof(customerId));
       
        var customer = await _ctx.Customers.FindAsync(customerId);
        if (customer == null) throw new InvalidOperationException($"Customer Id {customerId} does not exists");

        var baseDate = _utcNowProvider().AddMonths(-1);
        var ordersInThisMonth = await _ctx.Orders.CountAsync(s => s.CustomerId == customerId && s.OrderDate >= baseDate);
        if (ordersInThisMonth > 0) return false;

        var haveBoughtBefore = await _ctx.Customers.CountAsync(s => s.Id == customerId && s.Orders.Any());
        if (haveBoughtBefore == 0 && purchaseValue > 100) return false;

        var now = _utcNowProvider();
        if (now.Hour < 8 || now.Hour > 18 || now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
            return false;

        return true;
    }

}

