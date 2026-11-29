public static class Order
{
    public const int Rate = 8;

    public static string /*|*/Where() => Log.Expr(Rate);
}

public static class Pricing
{
}
