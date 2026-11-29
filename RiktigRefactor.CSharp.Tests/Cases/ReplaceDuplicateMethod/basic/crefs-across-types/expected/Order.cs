namespace Shop
{
    /// <summary>Orders; the discount is <see cref="Billing.Rules.Reduction(decimal)"/>, also <see cref="Billing.Rules.Reduction"/>.</summary>
    public static class Order
    {
        /// <summary>The total after <see cref="Billing.Rules.Reduction"/>.</summary>
        public static decimal Net(decimal amount) => amount - Billing.Rules.Reduction(amount);
    }
}
