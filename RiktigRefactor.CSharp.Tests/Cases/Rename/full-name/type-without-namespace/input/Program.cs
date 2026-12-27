using System;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "Order" };
        var name = names[0];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
