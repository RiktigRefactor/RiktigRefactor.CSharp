public class Order
{
    public int Quantity = 4;
}

public static class Pricing
{
    public static string /*|*/Report(Order order, int qty)
    {
        var line = Log.Line();
        return $"{Log.Member()} {Log.File()} {Log.Expr(qty * 2)} {line > 0} {order.Quantity}";
    }
}

class Program
{
    static void Main()
    {
        var text = Pricing.Report(new Order(), 3);
        if (text != "Report Program.cs qty * 2 True 4")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
