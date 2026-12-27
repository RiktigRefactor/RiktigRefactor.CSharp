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
        string[] names = { "Total", "App" };
        if (Order.Total() != 3 || names[0] != "Total")
        {
            throw new Exception("The text stays.");
        }
    }
}
