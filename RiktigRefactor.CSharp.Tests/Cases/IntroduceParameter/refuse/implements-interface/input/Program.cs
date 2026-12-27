class Program
{
    interface IShop
    {
        int Total() => 10;
    }

    class Shop : IShop
    {
        public int Total() => /*[*/1/*]*/;
    }

    static void Main()
    {
        IShop shop = new Shop();
        Check(shop.Total(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
