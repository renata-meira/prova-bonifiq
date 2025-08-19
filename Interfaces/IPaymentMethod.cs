public interface IPaymentMethod
{
    string Name { get; }
    Task ProcessPayment(decimal amount);
}
