using System;

namespace App;

[Obsolete("Use App.Order.Total.")]
class OldOrder
{
}

class Purchase
{
    public int Total => 3;
}

static class Program
{
    static string Describe(Exception exception) => exception.Message;

    static void Main()
    {
        Console.WriteLine("App.Order is here, " + new Purchase().Total);
        Console.Error.WriteLine($"App.Order has {new Purchase().Total}");
        System.Diagnostics.Debug.WriteLine("App.Order");
        string[] others = { "App.Orders", "My.App.Order", "App", "an order" };
        if (others.Length != 4 || Describe(new InvalidOperationException("App.Order is closed.")).Length != 20)
        {
            throw new Exception("The texts stay.");
        }
    }
}
