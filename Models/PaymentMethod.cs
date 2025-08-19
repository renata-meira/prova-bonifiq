public class PixPayment : IPaymentMethod
{
    public string Name => "pix";

    public Task ProcessPayment(decimal amount)
    {
     
        return Task.CompletedTask;
    }
}

public class CreditCardPayment : IPaymentMethod
{
    public string Name => "creditcard";

    public Task ProcessPayment(decimal amount)
    {
     
        return Task.CompletedTask;
    }
}

public class PaypalPayment : IPaymentMethod
{
    public string Name => "paypal";

    public Task ProcessPayment(decimal amount)
    {
         return Task.CompletedTask;
    }
}
