class Program
{
    static int Count;

    static int Next() => ++Count;

    static int Pair()
    {
        return Next() * 10 + /*[*/Next()/*]*/;
    }

    static int Swapped() => 0;

    static void Main()
    {
        Check(Pair(), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
