class Program
{
    static int Count;

    static bool Next() => ++Count > 0;

    static int Pick(bool isNew)
    {
        if (isNew)
        {
            if (/*[*/Next() && !isNew/*]*/)
            {
                return 1;
            }
        }

        return Count;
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
