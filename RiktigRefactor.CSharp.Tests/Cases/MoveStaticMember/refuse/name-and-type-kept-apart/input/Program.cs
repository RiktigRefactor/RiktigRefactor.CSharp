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

        string[] names = { "App.Order", "Twice" };
        if (!6.Equals(Type.GetType(names[0]).GetMethod(names[1])?.Invoke(null, new object[] { 3 })))
        {
            throw new Exception("Reflection calls the method.");
        }
    }
}
