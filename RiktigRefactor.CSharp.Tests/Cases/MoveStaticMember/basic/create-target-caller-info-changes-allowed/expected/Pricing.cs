internal static class Pricing
{
    public static string Where()
    {
        var file = Log.File();
        var text = Log.Expr(Order.Rate);
        return file + " " + text;
    }
}
