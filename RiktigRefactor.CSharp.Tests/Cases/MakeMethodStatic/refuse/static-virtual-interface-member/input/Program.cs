using System;

interface INamed<T>
{
    static virtual string Name(T value) => "default";
}

class Order : INamed<Order>
{
    public string /*|*/Name() => "order";
}

class Program
{
    static string Show<T>(T value)
        where T : INamed<T>
        => T.Name(value);

    static void Main()
    {
        var order = new Order();
        if (Show(order) != "default" || order.Name() != "order")
        {
            throw new Exception(Show(order));
        }
    }
}
