using System;

namespace App;

static class Target
{
}

class Order
{
    public static int /*|*/Twice(int number) => number * 2;
}

static class Program
{
    static void Main()
    {
        if (Order.Twice(3) != 6)
        {
            throw new Exception("The call gives 6.");
        }

        string[] names = { "App.Target", "Twice" };
        if (Type.GetType(names[0]).GetMethod(names[1]) is not null)
        {
            throw new Exception("The type has no such method.");
        }
    }
}
