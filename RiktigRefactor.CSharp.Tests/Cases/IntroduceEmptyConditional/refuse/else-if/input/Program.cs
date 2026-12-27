class Program
{
    static int Run(bool isNew, int count)
    {
        if (count == 1)
        {
            return 1;
        }
        else /*|*/if (count == 2)
        {
            return 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Run(true, 2), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
