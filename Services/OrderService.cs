using ProvaPub.Models;
using ProvaPub.Repository;

public class OrderService
{
    private readonly TestDbContext _ctx;
    private readonly IEnumerable<IPaymentMethod> _paymentMethods;

    public OrderService(TestDbContext ctx, IEnumerable<IPaymentMethod> paymentMethods)
    {
        _ctx = ctx;
        _paymentMethods = paymentMethods;
    }

    public async Task<Order> PayOrder(string paymentMethod, decimal paymentValue, int customerId)
    {
        var method = _paymentMethods.FirstOrDefault(m => m.Name == paymentMethod.ToLower());
        if (method == null)
            throw new InvalidOperationException($"Forma de pagamento '{paymentMethod}' não suportada.");

        await method.ProcessPayment(paymentValue);

        var order = new Order
        {
            Value = paymentValue,
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow 
        };

        await InsertOrder(order);

        var brasilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"); 
        order.OrderDate = TimeZoneInfo.ConvertTimeFromUtc(order.OrderDate, brasilTimeZone);

        return order;
    }

    private async Task<Order> InsertOrder(Order order)
    {
        var entity = (await _ctx.Orders.AddAsync(order)).Entity;
        await _ctx.SaveChangesAsync();
        return entity;
    }
}
