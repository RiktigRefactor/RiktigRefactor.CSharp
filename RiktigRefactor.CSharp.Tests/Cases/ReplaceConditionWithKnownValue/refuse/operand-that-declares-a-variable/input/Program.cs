class Program
{
    static int Pick(bool isNew, object value)
    {
        if (isNew)
        {
            if (/*[*/!isNew && value is int number/*]*/)
            {
                return 1;
            }
        }

        return 2;
    }

    static void Main()
    {
        Check(Pick(true, 5), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
