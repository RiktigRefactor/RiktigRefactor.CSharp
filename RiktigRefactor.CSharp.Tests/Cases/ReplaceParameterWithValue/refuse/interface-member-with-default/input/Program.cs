using System;

interface INamed
{
    string Name() => "default";
}

class Order : INamed
{
    public string Name(int /*|*/width)
    {
        return "order" + width;
    }
}

class Program
{
    static void Main()
    {
        var order = new Order();
        if (((INamed)order).Name() != "default" || order.Name(3) != "order3")
        {
            throw new Exception(((INamed)order).Name());
        }
    }
}
