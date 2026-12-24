using System;

interface INamed
{
    string Name() => "default";
}

class Order : INamed
{
    public static string /*|*/Name(Order order) => "order";
}

class Program
{
    static void Main()
    {
        INamed named = new Order();
        if (named.Name() != "default" || Order.Name(new Order()) != "order")
        {
            throw new Exception(named.Name());
        }
    }
}
