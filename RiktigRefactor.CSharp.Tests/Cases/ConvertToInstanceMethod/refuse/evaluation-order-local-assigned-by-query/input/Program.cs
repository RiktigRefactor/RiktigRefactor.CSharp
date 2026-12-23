using System;
using System.Linq;

class Order
{
    readonly int _size;

    public Order(int size)
    {
        this._size = size;
    }

    public static int /*|*/Total(int count, Order order) => count + order._size;
}

class Program
{
    static void Main()
    {
        var count = 1;
        var sizes = from number in new[] { 10 } select count = number;
        var total = Order.Total(count, new Order(sizes.Last()));
        if (total != 11)
        {
            throw new Exception($"Expected 11 but got {total}.");
        }
    }
}
