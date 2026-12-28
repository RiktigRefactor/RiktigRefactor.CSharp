class Program
{
    static int Total(int price)
    {
        var total = price + /*[*/5/*]*/;
#if OTHER
        total += 5;
#endif
        return total;
    }

    static void Main()
    {
        Check(Total(10), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
