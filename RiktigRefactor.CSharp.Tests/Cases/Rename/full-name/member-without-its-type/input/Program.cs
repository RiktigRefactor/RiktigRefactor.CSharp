using System;

namespace App;

class Order
{
    public static int /*|*/Total() => 3;
}

static class Program
{
    static void Main()
    {
        string[] names = { "Total and tax", "App" };
        if (Order.Total() != 3 || names[0] != "Total and tax")
        {
            throw new Exception("The text stays.");
        }
    }
}
