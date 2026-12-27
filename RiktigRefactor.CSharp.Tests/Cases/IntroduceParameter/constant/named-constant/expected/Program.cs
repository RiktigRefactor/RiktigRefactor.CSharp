class Program
{
    const int Rate = 3;

    static int Total(int price, int tax) => price * tax;

    class Shop
    {
        public static int Sell() => Total(4, Program.Rate);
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
