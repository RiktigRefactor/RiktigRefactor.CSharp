class Pricing
{
    static int /*keep:|*/Round(int value) => (value + 5) / 10 * 10;

    public static int Price(int raw) => Round(raw);
}

class Order
{
    public static int /*|*/Nearest(int amount) => (amount + 5) / 10 * 10;
}

class Program
{
    static void Main()
    {
        if (Order.Nearest(14) != 10 || Pricing.Price(15) != 20)
        {
            throw new System.Exception("wrong rounding");
        }
    }
}
