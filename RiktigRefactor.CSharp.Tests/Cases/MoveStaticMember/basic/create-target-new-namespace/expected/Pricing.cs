namespace Shop.Billing
{
    internal static class Pricing
    {
        public static int Tax(int amount) => amount / Order.Divisor;
    }
}
