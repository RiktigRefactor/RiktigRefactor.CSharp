class Order
{
    public int Price = 3;
}

class Program
{
    static int /*|*/Total(ref Order order)
    {
        var price = order.Price;
        order = new Order { Price = 4 };
        return price;
    }

    static void Main()
    {
        var order = new Order();
        if (Total(ref order) != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }

        if (order.Price != 4)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}
