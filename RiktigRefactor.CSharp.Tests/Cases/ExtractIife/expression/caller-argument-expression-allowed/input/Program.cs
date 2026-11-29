class Program
{
    static void Main()
    {
        var price = 3;
        var text = Log.Expr(/*[*/price * 2/*]*/);
        if (!text.Contains("price * 2", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
