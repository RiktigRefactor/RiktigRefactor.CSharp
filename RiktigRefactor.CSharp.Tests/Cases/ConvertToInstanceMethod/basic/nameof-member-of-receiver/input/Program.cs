using System;

class Order
{
    public int Price;
}

class Orders
{
    public static string /*|*/Describe(Order order) => nameof(order.Price) + " " + order.Price;
}

class Program
{
    static void Main()
    {
        var order = new Order { Price = 4 };
        var text = Orders.Describe(order);
        if (text != "Price 4")
        {
            throw new Exception(text);
        }
    }
}
