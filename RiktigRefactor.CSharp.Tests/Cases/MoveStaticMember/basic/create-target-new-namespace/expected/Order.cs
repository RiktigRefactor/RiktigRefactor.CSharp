namespace Shop
{
    public static class Order
    {
        public const int Divisor = 4;

        public static int Total(int amount) => amount + Billing.Pricing.Tax(amount);
    }
}
