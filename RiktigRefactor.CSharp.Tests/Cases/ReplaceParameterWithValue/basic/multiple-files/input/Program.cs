class Program
{
    static void Main()
    {
        var shop = new Shop();
        Check(shop.Total(2), 22);
        Check(Shop.Discounted(10), 19);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
