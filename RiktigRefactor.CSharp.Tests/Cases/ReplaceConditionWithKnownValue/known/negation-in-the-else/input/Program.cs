class Program
{
    static int Cost(string? kind)
    {
        if (kind is null)
        {
            return 0;
        }
        else if (/*[*/kind != null/*]*/)
        {
            return 19;
        }

        return 1;
    }

    static void Main()
    {
        Check(Cost(null), 0);
        Check(Cost("a"), 19);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
