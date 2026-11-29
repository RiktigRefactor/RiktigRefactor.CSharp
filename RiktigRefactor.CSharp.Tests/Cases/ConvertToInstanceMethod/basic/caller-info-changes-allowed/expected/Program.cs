class Program
{
    static void Main()
    {
        var order = new Order();
        var inner = order.Describe();
        var outer = Log.Expr(order.Describe().Length);
        if (!inner.EndsWith("Quantity", System.StringComparison.Ordinal) || !outer.Contains("Describe(", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
