class Program
{
    const int First = 1;
    #if FAST
    const int Second = 1;
    #else
    const int Second = 2;
    #endif

    static int Pick(int count)
    {
        if (count == First)
        {
            return /*[*/count == Second/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(1), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
