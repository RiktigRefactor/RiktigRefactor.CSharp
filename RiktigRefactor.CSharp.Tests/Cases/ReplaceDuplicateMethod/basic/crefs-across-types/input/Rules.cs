namespace Shop.Billing
{
    public static class Rules
    {
        public static decimal /*keep:|*/Reduction(decimal total) => total / 10m;
    }
}
