class Order
{
    public int Price = 3;
}

class Program
{
    static int /*|*/Total<T>(Order order, T other) => order.Price;

    static void Main()
    {
        if (Total(new Order(), 1) != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}
