class Program
{
    static int Total(int price, int tax) => price + tax;

    public static int Outside(int price) => Total(price, 5);

    static void Main()
    {
        Check(Outside(1), 6);
        Check(Shop.Sell(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
