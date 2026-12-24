class Order
{
    const int Rate = 2;

    public static int /*|*/Charge(int amount) => amount * Rate;
}

class Pricing
{
    const int Rate = 3;

    public static int /*keep:|*/Fee(int amount) => amount * Rate;
}

class Program
{
    static void Main()
    {
        if (Order.Charge(10) != 20 || Pricing.Fee(10) != 30)
        {
            throw new System.Exception("wrong charge");
        }
    }
}
