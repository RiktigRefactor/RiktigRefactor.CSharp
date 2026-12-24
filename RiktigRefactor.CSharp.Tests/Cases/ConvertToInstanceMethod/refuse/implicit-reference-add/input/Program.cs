class Order
{
    public int Price = 3;
}

class Program
{
    static void /*|*/Add(Order order, int more) => order.Price += more;

    static void Main()
    {
        var order = new Order();
        Add(order, 2);
        if (order.Price != 5)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}
