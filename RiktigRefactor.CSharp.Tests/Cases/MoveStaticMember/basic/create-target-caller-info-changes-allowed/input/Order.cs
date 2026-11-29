public static class Order
{
    public const int Rate = 8;

    public static string /*|*/Where()
    {
        var file = Log.File();
        var text = Log.Expr(Rate);
        return file + " " + text;
    }
}
