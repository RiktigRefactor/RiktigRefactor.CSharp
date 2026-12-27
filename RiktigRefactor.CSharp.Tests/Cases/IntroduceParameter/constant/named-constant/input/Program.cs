class Program
{
    const int Rate = 3;

    static int Total(int price) => price * /*[*/Program.Rate/*]*/;

    class Shop
    {
        public static int Sell() => Total(4);
    }

    static void Main()
    {
        Check(Shop.Sell(), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
