using System;

class Log
{
    public static string Text = "";
}

class Order
{
    public int Quantity = 2;
}

static class Pricing
{
    static Pricing() => Log.Text += "pricing ";

    public static int /*|*/Total(Order order) => order.Quantity * 3;
}

class Program
{
    static void Main()
    {
        var total = Pricing.Total(new Order());
        if (total != 6 || Log.Text != "pricing ")
        {
            throw new Exception(total + " " + Log.Text);
        }
    }
}
