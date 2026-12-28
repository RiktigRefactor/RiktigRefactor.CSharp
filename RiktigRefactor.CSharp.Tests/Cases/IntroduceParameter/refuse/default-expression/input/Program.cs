class Program
{
    static int Total(int price)
    {
        return price + /*[*/default(int)/*]*/;
    }

    static void Main()
    {
        Check(Total(10), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
