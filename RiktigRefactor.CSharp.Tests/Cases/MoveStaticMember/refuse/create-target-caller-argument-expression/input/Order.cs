public static class Order
{
    public static int /*|*/Tax(int a) => a / 4;

    public static string Describe() => Log.Expr(Tax(8));
}
