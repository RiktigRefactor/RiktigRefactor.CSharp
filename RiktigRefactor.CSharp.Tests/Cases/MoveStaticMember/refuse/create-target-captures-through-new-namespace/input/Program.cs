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

            if (Order.Tax(1) != 1)
            {
                throw new System.Exception("wrong Order.Tax");
            }
        }
    }
}
