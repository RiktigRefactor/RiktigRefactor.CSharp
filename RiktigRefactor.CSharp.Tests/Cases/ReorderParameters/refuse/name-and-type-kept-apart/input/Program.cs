using System;

namespace App;

class Order
{
    public static int /*|*/Minus(int first, int second) => first - second;
}

static class Program
{
    static void Main()
    {
        if (Order.Minus(9, 3) != 6)
        {
            throw new Exception("The call gives 6.");
        }

        string[] names = { "App.Order", "Minus" };
        if (!6.Equals(Type.GetType(names[0]).GetMethod(names[1])?.Invoke(null, new object[] { 9, 3 })))
        {
            throw new Exception("Reflection calls the method.");
        }
    }
}
