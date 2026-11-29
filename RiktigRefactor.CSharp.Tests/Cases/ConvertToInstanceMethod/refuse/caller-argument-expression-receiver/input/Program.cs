public class Order
{
    public int Quantity = 4;
}

public static class Pricing
{
    public static string /*|*/Describe(Order order) => Log.Expr(order.Quantity);
}

class Program
{
    static void Main()
    {
        var text = Pricing.Describe(new Order());
        if (text != "order.Quantity")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
