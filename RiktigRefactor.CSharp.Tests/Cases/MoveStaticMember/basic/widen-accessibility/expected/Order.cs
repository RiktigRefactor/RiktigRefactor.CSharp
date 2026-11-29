public static class Order
{
    static int Number => 7;

    internal static string Open = "[";

    public static string Describe() => Pricing.Wrap(Number);
}
