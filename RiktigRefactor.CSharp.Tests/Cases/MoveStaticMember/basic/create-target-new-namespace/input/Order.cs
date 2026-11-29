namespace Shop
{
    public static class Order
    {
        public const int Divisor = 4;

        public static int /*|*/Tax(int amount) => amount / Divisor;

        public static int Total(int amount) => amount + Tax(amount);
    }
}
