namespace Shop
{
    public static class Order
    {
        public static decimal Net(decimal amount) => amount - Billing.Rules.Reduction(amount);
    }
}
