class Program
{
    static void Main()
    {
        var price = 3;
        var text = Log.Expr(((System.Func<int, int>)(static (price) => price * 2))(price));
        if (!text.Contains("price * 2", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
