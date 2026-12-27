class Program
{
    static int Pick(bool isNew)
    {
        if (isNew)
        {
    #if FAST
            isNew = false;
    #endif
            return /*[*/isNew/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(true), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
