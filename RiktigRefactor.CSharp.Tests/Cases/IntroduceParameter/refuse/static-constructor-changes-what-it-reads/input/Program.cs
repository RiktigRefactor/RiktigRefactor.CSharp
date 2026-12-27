class Program
{
    static int Rate = 1;

    static class Shop
    {
        static Shop() { Rate = 5; }

        public static int Total(int price)
        {
            return /*[*/Program.Rate/*]*/ * price;
        }
    }

    static void Main()
    {
        Check(Shop.Total(2), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
