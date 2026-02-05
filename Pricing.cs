namespace MovesWave;

public static class Pricing
{
    public static decimal ApplyDiscount(decimal price, decimal percent) =>
        price - price * percent / 100m;

    public static T? FindMostExpensive<T>(IEnumerable<T> items, Func<T, decimal> selector)
    {
        return items.OrderByDescending(selector).FirstOrDefault();
    }
}
