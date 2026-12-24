using System;

struct Order
{
    static Order()
    {
        Console.WriteLine("initialized");
    }

    public readonly int /*|*/Total() => 5;
}

class Program
{
    static void Main()
    {
        var order = default(Order);
        var total = order.Total();
        if (total != 5)
        {
            throw new Exception("total " + total);
        }
    }
}
