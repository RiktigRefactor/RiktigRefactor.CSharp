class Program
{
    static int Total(int count)
    {
        var total = 0;
        for (var index = 0; index < count; index++)
        {
            if (index % 2 == 0)
            {
                total += /*[*/10/*]*/;
            }
        }

        return total;
    }

    static void Main()
    {
        Check(Total(5), 30);
        Check(Total(0), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
