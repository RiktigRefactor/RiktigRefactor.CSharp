using Other;

namespace Shop
{
    public static class Program
    {
        public static void Main()
        {
            if (Billing.Pricing.Tax(1) != 100)
            {
                throw new System.Exception("wrong Other.Billing.Pricing.Tax");
            }
        }
    }
}

namespace Other
{
    public static class Billing
    {
        public static class Pricing
        {
            public static int Tax(int amount) => amount * 100;
        }
    }
}
