using System;

class Order
{
    public int /*|*/Total() => 5;
}

class Program
{
    static void Main()
    {
        dynamic order = new Order();
        int total = order.Total();
        if (total != 5)
        {
            throw new Exception("total " + total);
        }
    }
}
