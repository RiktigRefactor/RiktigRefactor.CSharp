class Program
{
    static int Total(int price) => price + /*[*/5/*]*/;

    public static int Outside(int price) => Total(price);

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
