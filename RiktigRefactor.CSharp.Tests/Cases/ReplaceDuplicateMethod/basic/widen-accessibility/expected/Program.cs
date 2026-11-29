class Pricing
{
    internal static int Round(int value) => (value + 5) / 10 * 10;

    public static int Price(int raw) => Round(raw);
}

class Order
{
}

class Program
{
    static void Main()
    {
        if (Pricing.Round(14) != 10 || Pricing.Price(15) != 20)
        {
            throw new System.Exception("wrong rounding");
        }
    }
}
