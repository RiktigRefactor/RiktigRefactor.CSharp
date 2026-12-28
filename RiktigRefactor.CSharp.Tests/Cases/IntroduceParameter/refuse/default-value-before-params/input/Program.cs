class Program
{
    static int Total(params int[] prices)
    {
        return prices.Length + /*[*/5/*]*/;
    }

    static void Main()
    {
        Check(Total(10, 20), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
