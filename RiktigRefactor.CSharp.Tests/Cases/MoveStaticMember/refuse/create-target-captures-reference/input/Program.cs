using Other;

namespace Shop
{
    public static class Program
    {
        public static void Main()
        {
            if (Pricing.Tax(1) != 100)
            {
                throw new System.Exception("wrong Other.Pricing.Tax");
            }

            if (Order.Tax(1) != 1)
            {
                throw new System.Exception("wrong Order.Tax");
            }
        }
    }
}
