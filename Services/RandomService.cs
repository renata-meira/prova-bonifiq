namespace ProvaPub.Services;

public class RandomService
{
    private readonly Random _random;

    public RandomService()
    {
       
        _random = new Random();
    }

    public Task<int> GetRandom()
    {
        var number = _random.Next(100);
        return Task.FromResult(number);
    }
}
