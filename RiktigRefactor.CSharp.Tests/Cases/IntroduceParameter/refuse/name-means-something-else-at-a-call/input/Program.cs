class Program
{
    static int rate = 3;

    static int Total(int price)
    {
        return /*[*/rate/*]*/ * price;
    }

    static int Sell()
    {
        var rate = 100;
        return Total(2) + rate;
    }

    static void Main()
    {
        Check(Sell(), 106);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
