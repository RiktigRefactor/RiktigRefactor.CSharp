namespace Shop
{
    /// <summary>Orders; the discount is <see cref="Discount(decimal)"/>, also <see cref="Order.Discount"/>.</summary>
    public static class Order
    {
        public static decimal /*|*/Discount(decimal amount) => amount / 10m;

        /// <summary>The total after <see cref="Discount"/>.</summary>
        public static decimal Net(decimal amount) => amount - Discount(amount);
    }
}
