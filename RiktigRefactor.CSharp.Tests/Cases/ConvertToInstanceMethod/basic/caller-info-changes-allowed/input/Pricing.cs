public static class Pricing
{
    public static string /*|*/Describe(Order order)
    {
        var file = Log.File();
        var text = Log.Expr(order.Quantity);
        return file + " " + text;
    }
}
