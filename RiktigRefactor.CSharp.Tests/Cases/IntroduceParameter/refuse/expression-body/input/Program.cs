class Program
{
    static int calls;

    static int Next() => ++calls;

    static int Total(int price) => price + /*[*/Next()/*]*/;

    static void Main()
    {
        Check(Total(10), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
