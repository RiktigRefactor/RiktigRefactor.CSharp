interface IShop
{
    int Price(int count, int tax) => 1;
}

class Shop : IShop
{
    public int Price(int count)
    {
        return (count * 10) + /*[*/5/*]*/;
    }
}

class Program
{
    static void Main()
    {
        Check(new Shop().Price(1), 15);
        IShop shop = new Shop();
        Check(shop.Price(1, 5), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
