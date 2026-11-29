using Other;

namespace Shop
{
    public static class Program
    {
        public static void Main()
        {
            if (Order.Tax(8) != 2)
            {
                throw new System.Exception("wrong tax");
            }
#if LEGACY
            if (Pricing.Rate + Billing.Rate != 200)
            {
                throw new System.Exception("wrong rates");
            }
#endif
        }
    }
}
