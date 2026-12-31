using System;

namespace App;

class Order
{
    public static int Amount() => 3;
}

static class Program
{
    static void Main()
    {
        string[] names = { "Total and tax", "App" };
        if (Order.Amount() != 3 || names[0] != "Total and tax")
        {
            throw new Exception("The text stays.");
        }
    }
}
