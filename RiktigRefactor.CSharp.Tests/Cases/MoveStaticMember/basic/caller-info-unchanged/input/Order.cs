public static class Order
{
    public static string /*|*/Where()
    {
        var line = Log.Line();
        return $"{Log.Member()} {Log.File()} {Log.Expr(2 * 4)} {line > 0}";
    }
}

public static class Pricing
{
}
