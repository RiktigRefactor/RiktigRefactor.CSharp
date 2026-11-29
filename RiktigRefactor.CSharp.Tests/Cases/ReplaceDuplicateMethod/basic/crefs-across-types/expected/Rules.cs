namespace Shop.Billing
{
    public static class Rules
    {
        public static decimal Reduction(decimal total) => total / 10m;
    }
}
