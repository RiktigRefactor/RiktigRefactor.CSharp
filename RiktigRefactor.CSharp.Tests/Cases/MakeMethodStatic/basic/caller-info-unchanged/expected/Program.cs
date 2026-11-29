class Order
{
    int price = 2;

    public static string Report(Order order, int qty)
    {
        var line = Log.Line();
        return $"{Log.Member()} {Log.File()} {Log.Expr(qty * 2)} {line > 0} {order.price}";
    }
}

class Program
{
    static void Main()
    {
        var text = Order.Report(new Order(), 3);
        if (text != "Report Program.cs qty * 2 True 2")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
