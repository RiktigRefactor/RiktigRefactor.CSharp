class Order
{
    int price = 2;

    public string /*|*/Describe(int qty) => Log.Expr(price * qty);
}

class Program
{
    static void Main()
    {
        var order = new Order();
        var inner = order.Describe(3);
        var outer = Log.Expr(order.Describe(3).Length);
        if (!inner.EndsWith("price * qty", System.StringComparison.Ordinal) || !outer.Contains("Describe(", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
