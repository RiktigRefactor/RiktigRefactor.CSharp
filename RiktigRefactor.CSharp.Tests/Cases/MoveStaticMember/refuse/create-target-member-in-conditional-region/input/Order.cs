#if !LEGACY
public static class Order
{
    public const int Divisor = 4;

    public static int /*|*/Tax(int amount) => amount / Divisor;
}
#endif
