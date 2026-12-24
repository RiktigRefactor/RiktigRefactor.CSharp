namespace Shop.Billing
{
    public static class Rules
    {
        public static decimal /*keep:|*/Reduction(decimal total) => total > 100m ? total * 0.1m : 0m;
    }
}
