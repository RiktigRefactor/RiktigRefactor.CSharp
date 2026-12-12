using System;
using System.Runtime.CompilerServices;

class Order
{
    public int Total(int price, int quantity)
    {
        return /*[*/price * quantity/*]*/;
    }
}

static class Peek
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod)]
    public static extern int Subtotal(Order? order, int price, int quantity);
}

class Program
{
    static void Main()
    {
        bool found;
        try
        {
            Peek.Subtotal(null, 2, 3);
            found = true;
        }
        catch (MissingMethodException)
        {
            found = false;
        }

        if (new Order().Total(2, 3) != 6 || found)
        {
            throw new Exception("Order should have no method named Subtotal.");
        }
    }
}
