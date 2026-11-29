class Program
{
    static void Main()
    {
        var order = new Order();
        var inner = Pricing.Describe(order);
        var outer = Log.Expr(Pricing.Describe(order).Length);
        if (!inner.EndsWith("Quantity", System.StringComparison.Ordinal) || !outer.Contains("Describe(", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
