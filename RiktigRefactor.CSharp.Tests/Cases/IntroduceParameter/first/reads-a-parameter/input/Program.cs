class Program
{
    static int Total(int price, int count)
    {
        return /*[*/count * price - 1/*]*/;
    }

    static void Main()
    {
        var cost = 7;
        Check(Total(cost, 2), 13);
        Check(Total(-3, 2), -7);
        Check(Total(count: 4, price: cost), 27);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
