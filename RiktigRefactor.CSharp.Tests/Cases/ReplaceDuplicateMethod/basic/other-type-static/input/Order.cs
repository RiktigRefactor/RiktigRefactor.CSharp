namespace Shop
{
    public static class Order
    {
        public static decimal /*|*/Discount(decimal amount) => amount > 100m ? amount * 0.1m : 0m;

        public static decimal Net(decimal amount) => amount - Discount(amount);
    }
}
