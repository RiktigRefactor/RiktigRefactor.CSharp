class Order
{
    public int Price = 3;
}

static class Pricing<T>
{
    public static int /*|*/Total(Order order) => order.Price;
}

class Program
{
    static void Main()
    {
        if (Pricing<int>.Total(new Order()) != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}
