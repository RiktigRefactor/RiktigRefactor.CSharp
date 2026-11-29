class Order
{
    int price = 2;

    public static string Describe(Order order, int qty) => Log.Expr(order.price * qty);
}

class Program
{
    static void Main()
    {
        var order = new Order();
        var inner = Order.Describe(order, 3);
        var outer = Log.Expr(Order.Describe(order, 3).Length);
        if (!inner.EndsWith("price * qty", System.StringComparison.Ordinal) || !outer.Contains("Describe(", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
