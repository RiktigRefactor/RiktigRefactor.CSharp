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
        }
    }
}

namespace Other
{
    public static class Pricing
    {
        public static int Tax(int amount) => amount * 100;
    }
}
